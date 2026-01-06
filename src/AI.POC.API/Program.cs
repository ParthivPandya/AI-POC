using AI.POC.Core.Configuration;
using AI.POC.Core.Services;
using AI.POC.Core.SemanticKernel;
using AI.POC.RAG;
using AI.POC.Agents;
using AI.POC.Agents.Agents;
using Azure;
using Azure.AI.OpenAI;
using Azure.Search.Documents;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Azure AI settings
builder.Services.Configure<AzureAIConfiguration>(
    builder.Configuration.GetSection("AzureAI"));

var azureAIConfig = builder.Configuration.GetSection("AzureAI").Get<AzureAIConfiguration>() 
    ?? throw new InvalidOperationException("AzureAI configuration is required");

// Register Azure clients
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IOptions<AzureAIConfiguration>>().Value;
    return new OpenAIClient(
        new Uri(config.OpenAIEndpoint),
        new AzureKeyCredential(config.OpenAIApiKey));
});

builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IOptions<AzureAIConfiguration>>().Value;
    return new SearchClient(
        new Uri(config.AISearchEndpoint),
        config.AISearchIndexName,
        new AzureKeyCredential(config.AISearchApiKey));
});

// Register Semantic Kernel
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IOptions<AzureAIConfiguration>>().Value;
    return KernelFactory.CreateKernel(config, sp.GetRequiredService<ILoggerFactory>());
});

builder.Services.AddSingleton<SemanticKernelService>();

// Register core services
builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<IAISearchService, AISearchService>();
builder.Services.AddScoped<IOpenAIService, OpenAIService>();

// Register RAG pipeline
builder.Services.AddScoped<IRAGPipeline, RAGPipeline>();

// Register agents
builder.Services.AddScoped<IAgent, ResearchAgent>();
builder.Services.AddScoped<IAgent, AnalysisAgent>();
builder.Services.AddScoped<IAgentOrchestrator, AgentOrchestrator>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
