using System.Text.Json;
using System.Numerics.Tensors;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;
using SemanticSeeder;

/// <summary>
/// This utility prepares our data for semantic search. It converts text descriptions 
/// into mathematical vectors (embeddings) using a local AI model.
/// </summary>

// --- 1. CONFIGURATION ---
const string ModelFolderName = "bge-small-en-v1.5"; // bge-micro-v2 or bge-small-en-v1.5
const int VectorSize = 384; // The size of the mathematical vector produced by this model
const int MaxTokens = 512;  // The maximum amount of text the model can process at once

// --- 2. PATH SETUP ---
// We point to the shared assets folder located at the root of the solution.
string projectRoot = @"C:\LocalSemanticSearch";
string assetRoot = Path.Combine(projectRoot, "assets");
string modelFolder = Path.Combine(assetRoot, ModelFolderName);

string inputPath = Path.Combine(assetRoot, "Fruits_Dataset.json");
string outputPath = Path.Combine(modelFolder, "Fruits_Searchable.json");
string modelPath = Path.Combine(modelFolder, "model_quantized.onnx");
string vocabPath = Path.Combine(modelFolder, "vocab.txt");

// Check if the source data exists
if (!File.Exists(inputPath)) { Console.WriteLine($"Error: {inputPath} not found!"); return; }
if (!File.Exists(modelPath)) { Console.WriteLine($"Error: Model file missing at {modelPath}"); return; }

var fruits = JsonSerializer.Deserialize<List<FruitItem>>(File.ReadAllText(inputPath));

// --- 3. HARDWARE CONFIGURATION ---
// These settings control how the AI engine uses your computer's hardware.
using var sessionOptions = new SessionOptions
{
    // Sets how many CPU cores the engine should use. 
    // This can be adjusted based on the specific machine running the code.
    IntraOpNumThreads = 2,

    // Controls how tasks are executed. 'Sequential' is often better for 
    // consumer-grade CPUs, while 'Parallel' can benefit high-end servers.
    ExecutionMode = ExecutionMode.ORT_SEQUENTIAL,

    // Enables performance optimizations specific to the AI model.
    GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL
};

// Initialize the AI engine session
using var session = new InferenceSession(modelPath, sessionOptions);

// Initialize the Tokenizer (the component that turns text into numbers for the AI)
var bertOptions = new BertOptions { LowerCaseBeforeTokenization = true };
var tokenizer = BertTokenizer.Create(vocabPath, bertOptions);

Console.WriteLine($"--- Starting Semantic Seeding: [{ModelFolderName}] ---");

foreach (var fruit in fruits)
{
    // This model requires a "passage: " prefix for data being stored in a database.
    string textToEmbed = $"passage: {fruit.Description}";

    // Step A: Convert the text into numeric IDs.
    var encodedIds = tokenizer.EncodeToIds(textToEmbed);
    long[] inputIds = encodedIds.Take(MaxTokens).Select(x => (long)x).ToArray();

    // Create the supporting arrays required by the model architecture.
    long[] attentionMask = Enumerable.Repeat(1L, inputIds.Length).ToArray();
    long[] typeIds = new long[inputIds.Length];

    // Step B: Send the numeric data to the AI model for processing.
    var inputs = new List<NamedOnnxValue> {
        NamedOnnxValue.CreateFromTensor("input_ids",      new DenseTensor<long>(inputIds,      [1, inputIds.Length])),
        NamedOnnxValue.CreateFromTensor("attention_mask", new DenseTensor<long>(attentionMask, [1, inputIds.Length])),
        NamedOnnxValue.CreateFromTensor("token_type_ids", new DenseTensor<long>(typeIds,       [1, inputIds.Length]))
    };

    using var results = session.Run(inputs);

    /// <summary>
    /// The AI returns a large grid of data. We extract the "CLS token" (the first entry),
    /// which serves as the most accurate summary of the text's meaning.
    /// </summary>
    var outputValue = results.FirstOrDefault(x => x.Name == "last_hidden_state") ?? results.First();
    var tensor = outputValue.AsTensor<float>();

    float[] vector = new float[VectorSize];
    for (int i = 0; i < VectorSize; i++)
        vector[i] = tensor[0, 0, i];

    /// <summary>
    /// NORMALIZATION: We scale the vector so its length equals 1.
    /// This ensures mathematical consistency and speed during the search process.
    /// </summary>
    float norm = TensorPrimitives.Norm(vector);
    if (norm > 0) TensorPrimitives.Divide(vector, norm, vector);

    fruit.Vector = vector;
    Console.WriteLine($"[✓] Processed: {fruit.Description}");
}

// --- 4. SAVE THE SEARCH-READY DATASET ---
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
File.WriteAllText(outputPath, JsonSerializer.Serialize(fruits, jsonOptions));

Console.WriteLine($"\nSuccess! Searchable dataset created at:\n{outputPath}");
