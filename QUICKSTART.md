# Quick Start Guide

Get the AI-POC up and running in 5 minutes!

## Step 1: Prerequisites

- .NET 8.0 SDK installed
- Azure subscription with:
  - Azure OpenAI Service (with GPT-4 and text-embedding-ada-002 deployments)
  - Azure AI Search service

## Step 2: Configure Azure Resources

1. **Get your Azure OpenAI credentials:**
   - Endpoint: `https://your-resource.openai.azure.com/`
   - API Key: From Azure Portal → Your OpenAI Resource → Keys and Endpoint
   - Deployment names: `gpt-4` and `text-embedding-ada-002`

2. **Get your Azure AI Search credentials:**
   - Endpoint: `https://your-search-service.search.windows.net`
   - API Key: From Azure Portal → Your Search Service → Keys
   - Create an index named `knowledge-base` (use `scripts/create-search-index.json`)

## Step 3: Update Configuration

Edit `src/AI.POC.API/appsettings.json`:

```json
{
  "AzureAI": {
    "OpenAIEndpoint": "https://your-resource.openai.azure.com/",
    "OpenAIApiKey": "your-api-key-here",
    "OpenAIDeploymentName": "gpt-4",
    "EmbeddingDeploymentName": "text-embedding-ada-002",
    "AISearchEndpoint": "https://your-search-service.search.windows.net",
    "AISearchApiKey": "your-search-api-key",
    "AISearchIndexName": "knowledge-base"
  }
}
```

## Step 4: Build and Run

```bash
# Restore packages
dotnet restore

# Build the solution
dotnet build

# Run the API
cd src/AI.POC.API
dotnet run
```

The API will start at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## Step 5: Test the API

### Option 1: Using Swagger UI
1. Open `https://localhost:5001/swagger`
2. Try the `/api/rag/query` endpoint
3. Use the "Try it out" feature

### Option 2: Using cURL

```bash
# Index some content
curl -X POST "https://localhost:5001/api/rag/index" \
  -H "Content-Type: application/json" \
  -d '{"content": "Azure OpenAI provides GPT-4 and GPT-3.5 models.", "metadata": "Azure Docs"}'

# Query the RAG pipeline
curl -X POST "https://localhost:5001/api/rag/query" \
  -H "Content-Type: application/json" \
  -d '{"question": "What is Azure OpenAI?", "maxResults": 5}'

# Execute an agent
curl -X POST "https://localhost:5001/api/agent/execute-with-rag" \
  -H "Content-Type: application/json" \
  -d '{"query": "Research Azure AI services"}'
```

## Step 6: Verify Everything Works

1. ✅ API starts without errors
2. ✅ Swagger UI loads
3. ✅ Can index content
4. ✅ Can query RAG pipeline
5. ✅ Agents execute successfully

## Troubleshooting

### "Invalid API Key" Error
- Verify your API keys in `appsettings.json`
- Check that keys haven't expired
- Ensure you're using the correct endpoint

### "Index Not Found" Error
- Create the Azure AI Search index first
- Use `scripts/create-search-index.json` as a template
- Verify index name matches configuration

### "Deployment Not Found" Error
- Ensure GPT-4 and embedding models are deployed in Azure OpenAI
- Check deployment names match configuration
- Verify you have access to the deployments

### Build Errors
- Ensure .NET 8.0 SDK is installed: `dotnet --version`
- Restore packages: `dotnet restore`
- Clean and rebuild: `dotnet clean && dotnet build`

## Next Steps

- Read [README.md](README.md) for detailed documentation
- Check [EXAMPLES.md](EXAMPLES.md) for more usage examples
- Review [ARCHITECTURE.md](ARCHITECTURE.md) for system design details
- See [scripts/setup-azure-resources.md](scripts/setup-azure-resources.md) for Azure setup

## Need Help?

- Check the logs in the console output
- Review Azure service logs in Azure Portal
- Verify all Azure resources are running
- Ensure network connectivity to Azure services
