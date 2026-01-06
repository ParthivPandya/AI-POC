using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using AI.POC.Core.Configuration;

namespace AI.POC.Core.SemanticKernel;

public static class KernelFactory
{
    public static Kernel CreateKernel(
        AzureAIConfiguration config,
        ILoggerFactory loggerFactory)
    {
        var kernelBuilder = Kernel.CreateBuilder();

        // Add OpenAI chat completion service
        kernelBuilder.AddAzureOpenAIChatCompletion(
            deploymentName: config.OpenAIDeploymentName,
            endpoint: config.OpenAIEndpoint,
            apiKey: config.OpenAIApiKey);

        // Add logging
        kernelBuilder.Services.AddSingleton(loggerFactory);

        var kernel = kernelBuilder.Build();

        // Register built-in plugins
        RegisterPlugins(kernel);

        return kernel;
    }

    private static void RegisterPlugins(Kernel kernel)
    {
        // Register a chat plugin with common functions
        var chatPlugin = KernelPluginFactory.CreateFromFunctions(
            "ChatPlugin",
            "Provides chat and conversation capabilities",
            new[]
            {
                KernelFunctionFactory.CreateFromPrompt(
                    "You are a helpful AI assistant. Answer the following question: {{$input}}",
                    functionName: "AnswerQuestion",
                    description: "Answers a user's question"),
                
                KernelFunctionFactory.CreateFromPrompt(
                    "Summarize the following text: {{$input}}",
                    functionName: "Summarize",
                    description: "Summarizes provided text"),
                
                KernelFunctionFactory.CreateFromPrompt(
                    "Translate the following text to {{$language}}: {{$input}}",
                    functionName: "Translate",
                    description: "Translates text to a specified language")
            });

        kernel.Plugins.Add(chatPlugin);
    }
}
