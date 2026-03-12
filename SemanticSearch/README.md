# 🔍 SemanticSearch.API

**SemanticSearch.API** is a high-performance .NET 10 Web API that demonstrates **Hybrid Local-First Search**. By combining AI-driven "Meaning" search with traditional "Keyword" boosting, this engine can understand complex relationships—like matching a **"Sitaphal Custard Apple"** when a user searches for **"Indian Sweet"**—without needing that exact phrase in the database.
Running entirely offline via **ONNX Runtime**, this implementation provides a private, zero-cost, and ultra-fast search experience optimized for standard consumer hardware.

## 🚀 Key Features

*   **Hybrid Search Engine:** Orchestrates **Semantic Similarity** (Vector space) with **Lexical Boosting** (Exact string matching).
*   **Local-First Architecture:** Powered by **ONNX Runtime**; no cloud dependencies, no API latency, and total data privacy.
*   **Hardware Accelerated:** Uses **SIMD (Single Instruction, Multiple Data)** via `System.Numerics.Tensors` to process thousands of mathematical comparisons in milliseconds.
*   **Zero-Latency UI:** Optimized for real-time "search-as-you-type" performance.

## 🧠 How the Hybrid Search Works

The API uses a "Double-Check" logic to provide the most relevant results:

1.  **The AI Brain (Semantic)**: The user's query is converted into a 384-dimension vector. We use a **Dot Product** calculation to find fruits with the closest "mathematical meaning."
2.  **The Human Nudge (Lexical)**: If the user types an exact word found in the description (e.g., "Indian"), the system applies a **Normalized Lexical Boost**. This ensures that exact matches stay at the top while the AI fills in the "conceptually related" results below them.

---

## 🛠️ Configuration & Tuning

The engine is fully **Configuration-Driven** via `appsettings.json`. This allows you to tune the search behavior and hardware performance without recompiling the code.

```json
"SearchSettings": {
  "ModelName": "bge-small-en-v1.5", // or bge-micro-v2
  "VectorSize": 384,
  "SimilarityThreshold": 0.65,
  "MaxLexicalBoost": 0.02,
  "IntraOpNumThreads": 2,
  "SolutionRoot": "C:\\LocalSemanticSearch"
}
```

## 🛠️ Recommendations for Tuning:
*   **SimilarityThreshold**: Set to `0.65` for a generous "autocomplete" feel, or `0.75` for high-precision results.
*   **MaxLexicalBoost**: Set to `0.02` to give a gentle nudge to exact word matches.
*   **IntraOpNumThreads**: Match this to your physical CPU cores (e.g., `2` or `4` for laptops, `8+` for servers) to maximize search speed.

## 💻 Technical Stack
*   **Framework**: .NET 10 (LTS)
*   **AI Engine**: Microsoft.ML.OnnxRuntime
*   **Math**: System.Numerics.Tensors (SIMD)
*   **Model Supported**: 
    * `BAAI bge-small-en-v1.5` (Industry standard, high accuracy) 
    * `TaylorAI bge-micro-v2`  (Ultra-lightweight, high speed)

## 📡 API Usage

### Search Endpoint ###

`GET /api/fruits/autocomplete?q={query}`

### Example Query: ###
`https://localhost:7290/api/fruits/autocomplete?q=indian sweet`

### Example Response: ### 
```json
[
    {
        "id": 17,
        "code": "IN_AML",
        "description": "Amla Indian Gooseberry",
        "score": 0.829
    },
    {
        "id": 16,
        "code": "IN_CUS",
        "description": "Sitaphal Custard Apple",
        "score": 0.791
    },
    {
        "id": 24,
        "code": "US_RDA",
        "description": "Red Delicious Apple",
        "score": 0.79
    },
    {
        "id": 56,
        "code": "IN_KRI",
        "description": "Krishna Phal Passion Fruit",
        "score": 0.781
    },
    {
        "id": 57,
        "code": "IN_BER",
        "description": "Indian Jujube Ber",
        "score": 0.779
    },
    {
        "id": 91,
        "code": "GL_GOS",
        "description": "Gooseberry",
        "score": 0.775
    },
    {
        "id": 73,
        "code": "GL_GUA",
        "description": "Feijoa Pineapple Guava",
        "score": 0.774
    },
    {
        "id": 42,
        "code": "GL_PEA",
        "description": "Yellow Nectarine",
        "score": 0.771
    },
    {
        "id": 64,
        "code": "US_PSM",
        "description": "American Persimmon",
        "score": 0.769
    },
    {
        "id": 43,
        "code": "GL_RAS",
        "description": "Heritage Red Raspberry",
        "score": 0.768
    }
]
```

## 🏗️ Getting Started ## 
1. Ensure the **SemanticSeeder** has been run to generate the `Fruits_Searchable.json` file.
2. Verify the `SolutionRoot` path in `appsettings.json` points to your project folder.
3. Press **F5** in Visual Studio to launch the API.
4. Navigate to the root URL to view the interactive search interface (`index.html`).

## 📄 Case Study: "Indian Sweet" Search ## 
This query demonstrates the **Hybrid Intelligence** of the engine:

*   **Semantic Nuance:** Matches **Sitaphal Custard Apple (#2)** because the model associates "Custard" with "Sweet," even without a keyword match.
*   **Lexical Logic:** Matches **Amla Indian Gooseberry (#1)** because the `0.02` boost correctly prioritizes the exact word "Indian."
*   **Zero-Shot Knowledge:** Ranks **Krishna Phal Passion Fruit (#4)** highly because the model understands its tropical, sub-continental flavor profile natively.
