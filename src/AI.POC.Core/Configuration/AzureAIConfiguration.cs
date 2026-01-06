namespace AI.POC.Core.Configuration;

public class AzureAIConfiguration
{
    public string OpenAIEndpoint { get; set; } = string.Empty;
    public string OpenAIApiKey { get; set; } = string.Empty;
    public string OpenAIDeploymentName { get; set; } = "gpt-4";
    public string EmbeddingDeploymentName { get; set; } = "text-embedding-ada-002";
    public string AISearchEndpoint { get; set; } = string.Empty;
    public string AISearchApiKey { get; set; } = string.Empty;
    public string AISearchIndexName { get; set; } = "knowledge-base";
}
