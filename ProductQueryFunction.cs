using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using SKFProductAssistant.Services;
using SKFProductAssistant.Services.Interfaces;
using System.Net;

namespace SKFProductAssistant
{
    public class ProductQueryFunction
    {
        private readonly IOpenAIService _openAIService;
        private readonly IDatasheetService _datasheetService;
        private readonly ICacheService _cacheService;
        private readonly ILogger _logger;

        public ProductQueryFunction(IOpenAIService openAIService, 
                IDatasheetService datasheetService, 
                ICacheService cacheService, 
                ILoggerFactory loggerFactory)
        {
            _openAIService = openAIService;
            _datasheetService = datasheetService;
            _cacheService = cacheService;
            _logger = loggerFactory.CreateLogger<ProductQueryFunction>();
        }

        [Function("ProductQuery")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("Processing query.");

            string query = req.Query["query"] ?? await new StreamReader(req.Body).ReadToEndAsync();
            if (string.IsNullOrEmpty(query))
                return req.CreateResponse(HttpStatusCode.BadRequest);

            // Sanitize input (basic, to avoid injection; in prod, use AntiXSS)
            query = System.Web.HttpUtility.HtmlEncode(query);

            // This is simple hash for key, we can make this more secure if needed
            string cacheKey = $"query:{query.GetHashCode()}";

            string response = await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                (string product, string attribute) = await _openAIService.ExtractFromQueryAsync(query);
                if (product == "unknown" || attribute == "unknown")
                    return "I'm sorry, I can't find that information.";

                string value = _datasheetService.GetAttribute(product, attribute);
                if (value == null)
                    return "I'm sorry, I can't find that information.";

                return $"The {attribute.ToLower()} of the {product} bearing is {value}.";
            });

            HttpResponseData httpResponse = req.CreateResponse(HttpStatusCode.OK);
            await httpResponse.WriteStringAsync(response);
            return httpResponse;
        }
    }
}
