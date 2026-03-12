using System.Text.Json;
using System.Numerics.Tensors;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;
using SemanticSearch.Models;

namespace SemanticSearch.Services
{
    /// <summary>
    /// The core engine of the API. It performs "Hybrid Search" by combining:
    /// 1. Semantic Search (AI-driven "meaning" matching)
    /// 2. Lexical Boosting (Traditional "keyword" matching)
    /// </summary>
    public class SearchService : ISearchService, IDisposable
    {
        private readonly List<FruitItem> _fruits;
        private readonly InferenceSession _session;
        private readonly BertTokenizer _tokenizer;
        private readonly int _vectorSize;
        private readonly float _threshold;
        private readonly float _maxBoost = 0.02f; // Small bonus for exact word matches
        private const int MaxTokens = 512;        // Standard limit for BERT-based models

        public SearchService(IHostEnvironment env, IConfiguration config)
        {
            // 1. Load Settings from appsettings.json
            // We use a dedicated section to keep the configuration organized and readable.
            var settings = config.GetSection("SearchSettings");

            string modelName = settings["ModelName"] ?? "bge-small-en-v1.5";
            _vectorSize = settings.GetValue<int>("VectorSize", 384);
            _threshold = settings.GetValue<float>("SimilarityThreshold", 0.65f);
            _maxBoost = settings.GetValue<float>("MaxLexicalBoost", 0.02f);

            // 2. Dynamic Path Resolution
            // Instead of hardcoding, we pull the Solution Root from config. 
            // This makes the project "Clone-and-Run" friendly for other developers.
            string solutionRoot = settings["SolutionRoot"] ?? @"C:\LocalSemanticSearch";
            string assetRoot = Path.Combine(solutionRoot, "assets");
            string modelFolder = Path.Combine(assetRoot, modelName);

            // Load the searchable dataset (DNA) created by the SemanticSeeder
            string dataPath = Path.Combine(modelFolder, "Fruits_Searchable.json");
            _fruits = JsonSerializer.Deserialize<List<FruitItem>>(File.ReadAllText(dataPath)) ?? new();

            // 3. Hardware-Aware Session Configuration
            // We allow the user to tune the AI engine's CPU usage via the config file.
            var options = new Microsoft.ML.OnnxRuntime.SessionOptions
            {
                // TUNING: Match this to the number of physical CPU cores (e.g., 2, 4, 8)
                IntraOpNumThreads = settings.GetValue<int>("IntraOpNumThreads", 2),
                ExecutionMode = ExecutionMode.ORT_SEQUENTIAL
            };

            // Initialize the Local AI Model (ONNX)
            string modelPath = Path.Combine(modelFolder, "model_quantized.onnx");
            _session = new InferenceSession(modelPath, options);

            // 4. Setup the Translator (Tokenizer)
            // We use the same 'LowerCase' settings as the Seeder to ensure search consistency.
            string vocabPath = Path.Combine(modelFolder, "vocab.txt");
            var bertOptions = new BertOptions { LowerCaseBeforeTokenization = true };
            _tokenizer = BertTokenizer.Create(vocabPath, bertOptions);
        }

        /// <summary>
        /// Compares the user query against the entire dataset using hardware-accelerated math.
        /// </summary>
        public IEnumerable<(FruitItem Item, float Score)> Search(string query, int limit = 5)
        {
            if (string.IsNullOrWhiteSpace(query)) return Enumerable.Empty<(FruitItem, float)>();

            // Convert the search text into a mathematical vector
            // BGE models require the "query: " prefix for search terms
            float[] queryVector = GenerateEmbedding($"query: {query}");

            // Prepare for keyword matching (Lexical Boost)
            var queryWords = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return _fruits
                .Select(fruit =>
                {
                    /// <summary>
                    /// SEMANTIC MATCH: We use 'Dot Product' to find how close the 
                    /// query's meaning is to the fruit's description.
                    /// TensorPrimitives uses SIMD for extremely fast CPU calculations.
                    /// </summary>
                    float semanticScore = TensorPrimitives.Dot(queryVector, fruit.Vector!);

                    /// <summary>
                    /// LEXICAL BOOST: If the user typed an exact word found in the 
                    /// description, we give it a tiny score nudge. This ensures 
                    /// "exact matches" stay at the top.
                    /// </summary>
                    float boost = 0f;
                    if (queryWords.Length > 0)
                    {
                        int matchCount = queryWords.Count(word =>
                            fruit.Description.Contains(word, StringComparison.OrdinalIgnoreCase));

                        // Normalized boost: % of query words matched * max bonus
                        boost = ((float)matchCount / queryWords.Length) * _maxBoost;
                    }

                    return (Item: fruit, FinalScore: semanticScore + boost);
                })
                .Where(x => x.FinalScore > _threshold)
                .OrderByDescending(x => x.FinalScore)
                .Take(limit)
                .Select(x => (x.Item, (float)Math.Round(x.FinalScore, 4)));
        }

        /// <summary>
        /// Uses the AI model to turn a string of text into a mathematical vector.
        /// </summary>
        private float[] GenerateEmbedding(string text)
        {
            // Translate text into numeric IDs
            var encoded = _tokenizer.EncodeToIds(text);
            long[] inputIds = encoded.Take(MaxTokens).Select(x => (long)x).ToArray();

            // Prepare supporting data structures for the model
            long[] mask = Enumerable.Repeat(1L, inputIds.Length).ToArray();
            long[] typeIds = new long[inputIds.Length];

            var inputs = new List<NamedOnnxValue> {
                NamedOnnxValue.CreateFromTensor("input_ids", new DenseTensor<long>(inputIds, [1, inputIds.Length])),
                NamedOnnxValue.CreateFromTensor("attention_mask", new DenseTensor<long>(mask, [1, inputIds.Length])),
                NamedOnnxValue.CreateFromTensor("token_type_ids", new DenseTensor<long>(typeIds, [1, inputIds.Length]))
            };

            // Perform the "Inference" (AI Thinking)
            using var results = _session.Run(inputs);

            // Extract the CLS token (the first hidden state), representing the "essence" of the text
            var outputValue = results.FirstOrDefault(x => x.Name == "last_hidden_state") ?? results.First();
            var tensor = outputValue.AsTensor<float>();

            float[] vector = new float[_vectorSize];
            for (int i = 0; i < _vectorSize; i++)
            {
                vector[i] = tensor[0, 0, i];
            }

            /// <summary>
            /// We scale the vector to a length of 1.0 (Normalization).
            /// This allows us to use fast 'Dot Product' instead of slow 'Cosine Similarity'.
            /// </summary>
            float norm = TensorPrimitives.Norm(vector);
            if (norm > 0) TensorPrimitives.Divide(vector, norm, vector);

            return vector;
        }

        public void Dispose() => _session.Dispose();
    }
}
