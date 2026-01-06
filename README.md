# AI-POC: Agentic AI System Proof of Concept

A production-grade .NET 8.0 proof of concept demonstrating agentic AI systems, RAG (Retrieval Augmented Generation) pipelines, and intelligent automation using Azure AI services and Semantic Kernel.

## 🎯 Features

- **Agentic AI Orchestration**: Multi-agent system with intelligent routing and execution
- **RAG Pipeline**: Complete Retrieval Augmented Generation implementation with semantic search
- **Azure AI Integration**: 
  - Azure OpenAI for LLM capabilities
  - Azure AI Search for vector/semantic search
  - Embedding generation for semantic understanding
- **Semantic Kernel**: Microsoft Semantic Kernel integration for AI orchestration
- **RESTful API**: ASP.NET Core Web API with Swagger documentation
- **Production-Ready**: Proper dependency injection, logging, error handling, and configuration

## 🏗️ Architecture

```
AI-POC/
├── src/
│   ├── AI.POC.Core/          # Core services and infrastructure
│   │   ├── Configuration/     # Configuration models
│   │   ├── Services/          # Azure AI service implementations
│   │   └── SemanticKernel/   # Semantic Kernel integration
│   ├── AI.POC.RAG/            # RAG pipeline implementation
│   ├── AI.POC.Agents/         # Agent orchestration and agents
│   │   └── Agents/            # Individual agent implementations
│   └── AI.POC.API/            # ASP.NET Core Web API
```

## 📋 Prerequisites

- .NET 8.0 SDK or later
- Azure subscription with:
  - Azure OpenAI Service (with GPT-4 deployment)
  - Azure AI Search (formerly Cognitive Search)
  - Text embedding model deployment (e.g., text-embedding-ada-002)

## 🚀 Getting Started

### 1. Clone and Restore

```bash
git clone <repository-url>
cd AI-POC
dotnet restore
```

### 2. Configure Azure Services

Update `src/AI.POC.API/appsettings.json` with your Azure credentials:

```json
{
  "AzureAI": {
    "OpenAIEndpoint": "https://your-resource.openai.azure.com/",
    "OpenAIApiKey": "your-api-key",
    "OpenAIDeploymentName": "gpt-4",
    "EmbeddingDeploymentName": "text-embedding-ada-002",
    "AISearchEndpoint": "https://your-search-service.search.windows.net",
    "AISearchApiKey": "your-search-api-key",
    "AISearchIndexName": "knowledge-base"
  }
}
```

### 3. Set Up Azure AI Search Index

Create an Azure AI Search index with the following schema:

```json
{
  "name": "knowledge-base",
  "fields": [
    {
      "name": "id",
      "type": "Edm.String",
      "key": true
    },
    {
      "name": "content",
      "type": "Edm.String",
      "searchable": true,
      "analyzer": "en.microsoft"
    },
    {
      "name": "metadata",
      "type": "Edm.String",
      "searchable": false
    },
    {
      "name": "embedding",
      "type": "Collection(Edm.Single)",
      "dimensions": 1536,
      "vectorSearchProfile": "default-vector-profile"
    }
  ],
  "vectorSearch": {
    "profiles": [
      {
        "name": "default-vector-profile",
        "algorithm": "default-algorithm"
      }
    ],
    "algorithms": [
      {
        "name": "default-algorithm",
        "kind": "hnsw"
      }
    ]
  }
}
```

### 4. Build and Run

```bash
dotnet build
cd src/AI.POC.API
dotnet run
```

The API will be available at `https://localhost:5001` (or `http://localhost:5000`). Swagger UI will be available at `/swagger`.

## 📚 API Endpoints

### Agent Endpoints

#### Execute Agent
```http
POST /api/agent/execute
Content-Type: application/json

{
  "query": "What is artificial intelligence?",
  "context": {
    "userId": "user123"
  }
}
```

#### Execute Agent with RAG
```http
POST /api/agent/execute-with-rag
Content-Type: application/json

{
  "query": "Research the latest developments in AI",
  "context": null
}
```

### RAG Endpoints

#### Query RAG Pipeline
```http
POST /api/rag/query
Content-Type: application/json

{
  "question": "What are the benefits of using RAG?",
  "maxResults": 5
}
```

#### Index Content
```http
POST /api/rag/index
Content-Type: application/json

{
  "content": "Your document content here...",
  "metadata": "optional metadata"
}
```

#### Index Content Batch
```http
POST /api/rag/index-batch
Content-Type: application/json

{
  "contents": ["Content 1", "Content 2", "Content 3"],
  "metadata": ["Meta 1", "Meta 2", "Meta 3"]
}
```

## 🤖 Agents

### ResearchAgent
Handles research queries using the RAG pipeline to find and synthesize information.

**Capabilities:**
- Research queries
- Information retrieval
- Knowledge synthesis

### AnalysisAgent
Performs analysis and reasoning on provided data or queries.

**Capabilities:**
- Data analysis
- Comparison and evaluation
- Structured insights

## 🔧 Key Components

### RAG Pipeline
The RAG pipeline implements:
1. **Query Embedding**: Converts user queries to vector embeddings
2. **Semantic Search**: Searches Azure AI Search for relevant documents
3. **Context Building**: Aggregates search results into context
4. **Answer Generation**: Uses OpenAI with context to generate answers

### Agent Orchestrator
Intelligently routes queries to appropriate agents based on:
- Query keywords and intent
- Agent capabilities
- Context requirements

### Semantic Kernel Integration
Provides:
- Plugin-based function execution
- Prompt templating
- Function chaining and orchestration

## 🧪 Testing

### Using Swagger UI
1. Navigate to `/swagger` when the API is running
2. Use the interactive API documentation to test endpoints

### Using cURL

```bash
# Test RAG query
curl -X POST "https://localhost:5001/api/rag/query" \
  -H "Content-Type: application/json" \
  -d '{"question": "What is machine learning?", "maxResults": 5}'

# Test agent execution
curl -X POST "https://localhost:5001/api/agent/execute-with-rag" \
  -H "Content-Type: application/json" \
  -d '{"query": "Research quantum computing"}'
```

## 📦 NuGet Packages

- **Microsoft.SemanticKernel** (1.0.1) - AI orchestration framework
- **Azure.AI.OpenAI** (1.0.0-beta.17) - Azure OpenAI client
- **Azure.Search.Documents** (11.5.0) - Azure AI Search client
- **Microsoft.Extensions.*** - Dependency injection and configuration

## 🏭 Production Considerations

### Security
- Store API keys in Azure Key Vault or environment variables
- Implement authentication and authorization
- Use HTTPS in production
- Validate and sanitize all inputs

### Performance
- Implement caching for frequent queries
- Use async/await throughout
- Consider connection pooling
- Monitor and log performance metrics

### Scalability
- Consider using Azure Functions or Container Apps for serverless scaling
- Implement rate limiting
- Use Azure Application Insights for monitoring
- Consider distributed caching (Redis)

### Best Practices
- Add comprehensive unit and integration tests
- Implement retry policies for Azure service calls
- Add health check endpoints
- Use structured logging
- Implement circuit breakers for resilience

## 🔮 Future Enhancements

- [ ] Additional agent types (CodeAgent, DataAgent, etc.)
- [ ] Multi-turn conversation support
- [ ] Streaming responses for better UX
- [ ] Custom vector database support (Pinecone, Qdrant, etc.)
- [ ] Advanced prompt engineering and few-shot learning
- [ ] Integration with Microsoft AI Foundry
- [ ] AutoGen or Agent Framework integration
- [ ] Azure Fabric integration for data engineering

## 📝 License

This is a proof of concept project. Please ensure compliance with Azure OpenAI usage policies and terms of service.

## 🤝 Contributing

This is a POC project. For production use, consider:
- Adding comprehensive error handling
- Implementing retry policies
- Adding telemetry and monitoring
- Writing unit and integration tests
- Adding API versioning
- Implementing authentication/authorization

## 📞 Support

For Azure AI services support:
- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [Azure AI Search Documentation](https://learn.microsoft.com/azure/search/)
- [Semantic Kernel Documentation](https://learn.microsoft.com/semantic-kernel/)
