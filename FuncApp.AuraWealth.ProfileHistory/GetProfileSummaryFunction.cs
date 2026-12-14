using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FuncApp.AuraWealth.ProfileHistory;

public class GetProfileSummaryFunction
{
    private readonly ILogger<GetProfileSummaryFunction> _logger;

    public GetProfileSummaryFunction(ILogger<GetProfileSummaryFunction> logger)
    {
        _logger = logger;
    }

    [Function("GetProfileSummary")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}