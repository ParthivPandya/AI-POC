using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using AI.POC.Core.Configuration;
using Microsoft.Extensions.Options;

namespace AI.POC.Core.SemanticKernel;

public class SemanticKernelService
{
    private readonly Kernel _kernel;
    private readonly ILogger<SemanticKernelService> _logger;

    public SemanticKernelService(
        Kernel kernel,
        ILogger<SemanticKernelService> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public Kernel Kernel => _kernel;

    public async Task<string> InvokeFunctionAsync(string functionName, string input, Dictionary<string, object>? variables = null)
    {
        try
        {
            var function = _kernel.Plugins.GetFunction("ChatPlugin", functionName);
            if (function == null)
            {
                throw new InvalidOperationException($"Function {functionName} not found");
            }

            var arguments = new KernelArguments();
            arguments["input"] = input;
            
            if (variables != null)
            {
                foreach (var variable in variables)
                {
                    arguments[variable.Key] = variable.Value;
                }
            }

            var result = await _kernel.InvokeAsync(function, arguments);
            return result.GetValue<string>() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking function {FunctionName}", functionName);
            throw;
        }
    }

    public async Task<string> InvokePromptAsync(string prompt, Dictionary<string, object>? variables = null)
    {
        try
        {
            var arguments = new KernelArguments();
            
            if (variables != null)
            {
                foreach (var variable in variables)
                {
                    arguments[variable.Key] = variable.Value;
                }
            }

            var result = await _kernel.InvokePromptAsync(prompt, arguments);
            return result.GetValue<string>() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking prompt");
            throw;
        }
    }
}
