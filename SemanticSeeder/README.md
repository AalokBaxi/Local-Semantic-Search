# 🛠️ SemanticSeeder

**SemanticSeeder** is a high-performance .NET 10 utility designed to bridge the gap between raw text and AI-powered search. It processes a standard dataset (like a list of fruits) and generates a "Searchable" version by calculating a mathematical **Vector** for every item.

## 🧠 How it Works
Traditional search looks for exact letters. **Semantic Search** looks for meaning. 

1. **Load**: It reads your raw JSON data (e.g., `Fruits_Dataset.json`).
2. **Translate**: It uses a **Tokenizer** to turn human words into numeric IDs.
3. **Inference**: It passes those IDs through a local **AI Model (ONNX)**.
4. **DNA Extraction**: It extracts a "Vector" (a list of 384 numbers) that represents the "DNA" of that text's meaning.
5. **Save**: It saves a new `Fruits_Searchable.json` file that includes these vectors, ready for the API to use.

---

## 🏗️ Technical Foundation

### 1. The Model
This project is configured to use the **bge-micro-v2** or **BGE-Small-en-v1.5** model, a world-class embedding model optimized for English.

*   **Original Model on Hugging Face**: 
    * [TaylorAI/bge-micro-v2](https://huggingface.co/TaylorAI/bge-micro-v2)
    * [BAAI/bge-small-en-v1.5](https://huggingface.co/BAAI/bge-small-en-v1.5)
*   **ONNX Optimized Version on Hugging Face**: 
    * [TaylorAI/bge-micro-v2 (Quantized)](https://huggingface.co/TaylorAI/bge-micro-v2/tree/main/onnx)
    * [BAAI/bge-small-en-v1.5 (Quantized)](https://huggingface.co/BAAI/bge-small-en-v1.5/tree/main/onnx)
*   **Vector Size**: 384 dimensions.

Note: For `BGE-Small-en-v1.5` update the `model.onnx` to `model_quantized.onnx` in `C:\LocalSemanticSearch\assets\bge-small-en-v1.5`

### 2. Performance & Portability
*   **Local-First**: Runs entirely on the CPU using **ONNX Runtime**. No cloud costs, latency, or data privacy concerns.
*   **Hardware Tuning**: Includes configurable `IntraOpNumThreads` and `ExecutionMode` settings. These allow the engine to be tuned for different environments, from a local laptop to high-end cloud servers.
*   **SIMD Acceleration**: Utilizes `System.Numerics.Tensors` for hardware-accelerated mathematical operations.

---

## 🚀 Getting Started

### Prerequisites
*   **.NET 10 SDK**
*   The `assets` folder must be located at the root of the solution (`C:\LocalSemanticSearch\assets`).

### Configuration
You can toggle between different models by changing the `ModelFolderName` variable in `Program.cs`:
```csharp
// Targets the specific model folder like bge-micro-v2 or bge-small-en-v1.5
const string ModelFolderName = "bge-small-en-v1.5"; 
```
---

## 🚀 Execution

### Running the Seeder
*   Ensure your source data is in `assets/Fruits_Dataset.json`.
*   Open the solution in Visual Studio or use the CLI: `dotnet run`.
*   The console will display a `[✓]` for every item successfully processed.
*   The final searchable file will be saved directly into the model's specific asset folder: `assets/[ModelFolderName]/Fruits_Searchable.json`

---

## 📄 Data Format Example

Input (`Fruits_Dataset.json`):
```json
{
  "Id": 1,
  "Code": "AU_MAC",
  "Description": "Macadamia Nut"
}
```

Output (`Fruits_Searchable.json`):
```json
{
  "Id": 1,
  "Code": "AU_MAC",
  "Description": "Macadamia Nut",
  "Vector": [ 0.0123, -0.0456, 0.7891, ... ] 
}
```
