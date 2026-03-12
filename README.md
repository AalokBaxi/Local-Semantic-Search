# 🛰️ Local Semantic Search (.NET 10)

A high-performance, local-first search ecosystem that combines **AI-driven Semantic Meaning** with **Traditional Keyword Boosting**. This toolkit allows you to perform "intelligent" searches—like finding a **"Sitaphal Custard Apple"** when searching for **"Indian Sweet"**—entirely offline on consumer-grade hardware.

---

## 🏗️ Project Architecture

This solution is divided into two distinct phases to ensure maximum performance and separation of concerns:

### 1. 🛠️ [SemanticSeeder](./SemanticSeeder)
**The Data Factory.** 
This utility processes your raw data (e.g., `Fruits_Dataset.json`) and uses a local **ONNX** AI model to pre-calculate a 384-dimensional "Mathematical DNA" (Vector) for every item. It saves this enriched data into a search-ready JSON file.

### 2. 🔍 [SemanticSearch.API](./SemanticSearch.API)
**The Search Engine.** 
A high-performance Web API that serves the enriched data. It uses **SIMD (Single Instruction, Multiple Data)** hardware acceleration to compare a user's query against thousands of vectors in milliseconds. It features a **Hybrid Logic** that balances AI "intelligence" with exact keyword matching.

---

## 🧠 Why "Local-First"?

*   **Total Privacy**: No data ever leaves your machine. Perfect for sensitive or proprietary datasets.
*   **Zero Cost**: No monthly OpenAI or Azure Cognitive Search subscriptions.
*   **Zero Latency**: By running the AI models locally via **ONNX Runtime**, search results are delivered in sub-10ms "search-as-you-type" speed.

---

## 🚀 Getting Started

### Prerequisites
*   **.NET 10 SDK (LTS)**
*   **Visual Studio 2022/2026** (with .NET 10 support)

### Setup & Execution  
1.  **Clone the Repository**: Ensure the `assets` folder is located at the root: `C:\LocalSemanticSearch\assets`.
2.  **Seed the Data**: Run the **SemanticSeeder** project first. This will generate the `Fruits_Searchable.json` file inside your chosen model's asset folder.
3.  **Launch the API**: Run the **SemanticSearch.API** project.
4.  **Explore**: Navigate to `https://localhost:7186/index.html` to use the interactive search interface.
 
Note: Update the SolutionRoot path in appsettings.json to match your local folder location.

---

## 📖 Case Study: The "Indian Sweet" Logic

This project demonstrates **Hybrid Intelligence**. When a user searches for **"Indian Sweet"**, the system uses two layers of logic:

*   **Layer 1 (Lexical)**: The `0.02` Keyword Boost ensures that fruits with the word "Indian" in their description (like **Amla**) rise to the top.
*   **Layer 2 (Semantic)**: The AI "Brain" understands that "Custard" and "Apple" represent sweet flavor profiles, correctly ranking the **Sitaphal Custard Apple** in the top 3, even without an exact keyword match.

---

## 🛠️ Technical Stack
*   **Language**: C# / .NET 10
*   **AI Inference**: Microsoft.ML.OnnxRuntime
*   **Math Acceleration**: System.Numerics.Tensors (SIMD)
*   **Supported Models**: 
    * `BAAI bge-small-en-v1.5` (High-Precision)
    * `TaylorAI bge-micro-v2` (Ultra-Fast)
