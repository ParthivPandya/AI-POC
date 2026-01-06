# Azure OpenAI Setup Guide

## Understanding the Difference

**OpenAI API Key** (starts with `sk-proj-` or `sk-`):
- Used with `https://api.openai.com/`
- Direct OpenAI service
- Not compatible with Azure OpenAI endpoints

**Azure OpenAI API Key**:
- Found in Azure Portal
- Used with Azure OpenAI endpoints like `https://your-resource.openai.azure.com/`
- Required for Azure OpenAI resources

## Getting Your Azure OpenAI API Key

Since you have the endpoint `https://ai-prod-openai-001.openai.azure.com/`, you have an Azure OpenAI resource. Here's how to get the correct API key:

### Step 1: Access Azure Portal
1. Go to [Azure Portal](https://portal.azure.com)
2. Sign in with your Azure account

### Step 2: Find Your Azure OpenAI Resource
1. Search for "ai-prod-openai-001" in the search bar
2. Or navigate to: **All Resources** → Find "ai-prod-openai-001"

### Step 3: Get the API Key
1. Click on your Azure OpenAI resource
2. Go to **Keys and Endpoint** (in the left menu under "Resource Management")
3. You'll see two keys: **KEY 1** and **KEY 2**
4. Copy either **KEY 1** or **KEY 2** (they both work)
5. The key will look something like: `a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6`

### Step 4: Get the Endpoint URL
1. In the same **Keys and Endpoint** page
2. Copy the **Endpoint** value
3. It should be: `https://ai-prod-openai-001.openai.azure.com/`
4. Make sure it ends with a trailing slash `/`

### Step 5: Verify Your Deployments
1. In your Azure OpenAI resource, go to **Model deployments** (in the left menu)
2. Verify you have these deployments:
   - **gpt-4o** (or similar) - for chat completions
   - **text-embedding-ada-002** (or similar) - for embeddings
3. Note the exact deployment names (case-sensitive)

## Update Your Configuration

Update `src/AI.POC.API/appsettings.json`:

```json
{
  "AzureAI": {
    "OpenAIEndpoint": "https://ai-prod-openai-001.openai.azure.com/",
    "OpenAIApiKey": "a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6",
    "OpenAIDeploymentName": "gpt-4o",
    "EmbeddingDeploymentName": "text-embedding-ada-002",
    "AISearchEndpoint": "https://your-search-service.search.windows.net",
    "AISearchApiKey": "your-search-api-key-here",
    "AISearchIndexName": "knowledge-base"
  }
}
```

## Important Notes

### Endpoint Format
- ✅ **Correct**: `https://ai-prod-openai-001.openai.azure.com/` (base URL with trailing slash)
- ❌ **Wrong**: `https://ai-prod-openai-001.openai.azure.com/openai/deployments/gpt-4o/chat/completions?api-version=2024-11-20` (full API endpoint)

The SDK handles the full path construction. You only need the base endpoint.

### API Key Format
- ✅ **Azure OpenAI Key**: `a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6` (32 characters, alphanumeric)
- ❌ **OpenAI Key**: `sk-proj-...` (won't work with Azure endpoints)

### Deployment Names
- Must match exactly what you see in Azure Portal
- Case-sensitive
- Common names:
  - `gpt-4`, `gpt-4o`, `gpt-35-turbo` for chat
  - `text-embedding-ada-002`, `text-embedding-3-small` for embeddings

## Testing Your Configuration

After updating your configuration, test it:

```bash
cd src/AI.POC.API
dotnet run
```

Then try a simple API call:

```bash
curl -X POST "https://localhost:5001/api/rag/query" \
  -H "Content-Type: application/json" \
  -d '{"question": "Hello, test", "maxResults": 1}'
```

## Common Errors

### "Invalid API Key"
- You're using an OpenAI API key instead of Azure OpenAI key
- Get the key from Azure Portal → Keys and Endpoint

### "Deployment Not Found"
- Check deployment name matches exactly (case-sensitive)
- Verify deployment exists in Azure Portal → Model deployments

### "Endpoint Not Found"
- Ensure endpoint ends with `/`
- Use base URL, not full API path
- Verify resource exists in Azure Portal

### "401 Unauthorized"
- API key is incorrect or expired
- Regenerate key in Azure Portal if needed

## Alternative: Using OpenAI Directly

If you want to use OpenAI directly (not Azure OpenAI), you would need to:
1. Modify the code to use OpenAI SDK instead of Azure OpenAI SDK
2. Use endpoint: `https://api.openai.com/`
3. Use your OpenAI API key (starts with `sk-`)

However, this POC is designed for Azure OpenAI, so using Azure OpenAI is recommended.
