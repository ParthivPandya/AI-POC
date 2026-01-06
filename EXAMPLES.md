# Usage Examples

This document provides practical examples of using the AI-POC API.

## Prerequisites

1. Ensure the API is running (`dotnet run` in `src/AI.POC.API`)
2. Update `appsettings.json` with your Azure credentials
3. Have some content indexed in Azure AI Search (or use the index endpoints)

## Example 1: Index Content for RAG

Before querying, you need to index some content:

```bash
curl -X POST "https://localhost:5001/api/rag/index" \
  -H "Content-Type: application/json" \
  -d '{
    "content": "Azure OpenAI Service provides REST API access to OpenAI's powerful language models including GPT-4, GPT-3.5-Turbo, and Embeddings model series. These models can be easily adapted to your specific task including but not limited to content generation, summarization, semantic search, and natural language to code translation.",
    "metadata": "Azure OpenAI Documentation"
  }'
```

Index multiple documents:

```bash
curl -X POST "https://localhost:5001/api/rag/index-batch" \
  -H "Content-Type: application/json" \
  -d '{
    "contents": [
      "Semantic Kernel is an open-source SDK that lets you easily combine AI services like OpenAI, Azure OpenAI, and Hugging Face with conventional programming languages.",
      "RAG (Retrieval Augmented Generation) enhances the accuracy and reliability of generative AI models with facts fetched from external knowledge bases.",
      "Vector databases store data as high-dimensional vectors, enabling efficient similarity search and retrieval."
    ],
    "metadata": [
      "Semantic Kernel",
      "RAG",
      "Vector Databases"
    ]
  }'
```

## Example 2: Query RAG Pipeline

Ask questions about the indexed content:

```bash
curl -X POST "https://localhost:5001/api/rag/query" \
  -H "Content-Type: application/json" \
  -d '{
    "question": "What is RAG?",
    "maxResults": 5
  }'
```

Response:
```json
{
  "answer": "RAG (Retrieval Augmented Generation) enhances the accuracy and reliability of generative AI models with facts fetched from external knowledge bases..."
}
```

## Example 3: Execute Agent (Simple)

Use an agent to process a query:

```bash
curl -X POST "https://localhost:5001/api/agent/execute" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "Analyze the benefits of using semantic search",
    "context": {
      "userId": "user123",
      "sessionId": "session456"
    }
  }'
```

Response:
```json
{
  "result": "Semantic search provides several key benefits...",
  "steps": [
    {
      "agentName": "AnalysisAgent",
      "action": "Processed query: Analyze the benefits of using semantic search",
      "result": "...",
      "confidence": 0.8
    }
  ],
  "success": true,
  "error": null
}
```

## Example 4: Execute Agent with RAG

Combine agent intelligence with RAG for enhanced results:

```bash
curl -X POST "https://localhost:5001/api/agent/execute-with-rag" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "Research the latest developments in vector databases",
    "context": null
  }'
```

This will:
1. Use RAG to find relevant information
2. Route to appropriate agent (ResearchAgent)
3. Synthesize the results

## Example 5: Research Query

ResearchAgent handles research queries:

```bash
curl -X POST "https://localhost:5001/api/agent/execute-with-rag" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "Find information about Azure AI services",
    "context": null
  }'
```

## Example 6: Analysis Query

AnalysisAgent handles analysis queries:

```bash
curl -X POST "https://localhost:5001/api/agent/execute" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "Compare RAG and fine-tuning approaches for AI applications",
    "context": {
      "data": "RAG uses external knowledge bases, fine-tuning modifies model weights"
    }
  }'
```

## Using Swagger UI

1. Navigate to `https://localhost:5001/swagger`
2. Expand the desired endpoint
3. Click "Try it out"
4. Fill in the request body
5. Click "Execute"

## C# Client Example

```csharp
using System.Net.Http.Json;

var client = new HttpClient();
client.BaseAddress = new Uri("https://localhost:5001");

// Index content
var indexRequest = new
{
    content = "Your content here",
    metadata = "Optional metadata"
};
await client.PostAsJsonAsync("/api/rag/index", indexRequest);

// Query RAG
var queryRequest = new
{
    question = "What is AI?",
    maxResults = 5
};
var response = await client.PostAsJsonAsync("/api/rag/query", queryRequest);
var result = await response.Content.ReadFromJsonAsync<RAGQueryResponse>();

// Execute agent
var agentRequest = new
{
    query = "Research quantum computing",
    context = new Dictionary<string, object>()
};
var agentResponse = await client.PostAsJsonAsync("/api/agent/execute-with-rag", agentRequest);
```

## Python Client Example

```python
import requests

base_url = "https://localhost:5001"

# Index content
index_response = requests.post(
    f"{base_url}/api/rag/index",
    json={
        "content": "Your content here",
        "metadata": "Optional metadata"
    },
    verify=False  # For self-signed certs in dev
)

# Query RAG
query_response = requests.post(
    f"{base_url}/api/rag/query",
    json={
        "question": "What is AI?",
        "maxResults": 5
    },
    verify=False
)
result = query_response.json()

# Execute agent
agent_response = requests.post(
    f"{base_url}/api/agent/execute-with-rag",
    json={
        "query": "Research quantum computing",
        "context": None
    },
    verify=False
)
```

## Error Handling

All endpoints return appropriate HTTP status codes:

- `200 OK`: Success
- `400 Bad Request`: Invalid request
- `500 Internal Server Error`: Server error

Error response format:
```json
{
  "error": "Error message here"
}
```

## Best Practices

1. **Index Content First**: Always index relevant content before querying
2. **Use Appropriate Agents**: Let the orchestrator select agents, or structure queries to trigger specific agents
3. **Provide Context**: Include relevant context in agent requests for better results
4. **Batch Operations**: Use batch indexing for multiple documents
5. **Error Handling**: Always handle errors gracefully in your client code
6. **Rate Limiting**: Be mindful of API rate limits for Azure services

## Troubleshooting

### No Results from RAG Query
- Ensure content is indexed in Azure AI Search
- Check that the search index is properly configured
- Verify Azure AI Search credentials

### Agent Selection Issues
- Check query keywords match agent capabilities
- Review logs for agent selection logic
- Try rephrasing queries

### Azure Service Errors
- Verify all Azure credentials are correct
- Check Azure service quotas and limits
- Review Azure service logs in Azure Portal
