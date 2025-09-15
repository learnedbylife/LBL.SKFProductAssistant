using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using SKFProductAssistant.Services.Interfaces;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SKFProductAssistant.Services
{
    public class OpenAIService: IOpenAIService
    {
        private readonly OpenAIClient _client;
        private readonly string _deploymentName;

        public OpenAIService(IConfiguration configuration)
        {
            IConfigurationSection openAIConfig = configuration.GetSection("AzureOpenAI");

            string endpoint = openAIConfig["Endpoint"];
            string key = openAIConfig["Key"];

            _deploymentName = openAIConfig["DeploymentName"];

            _client = new OpenAIClient(new Uri(endpoint),
                //new DefaultAzureCredential()
                new AzureKeyCredential(key)
                );
        }

        public async Task<(string Product, string Attribute)> ExtractFromQueryAsync(string query)
        {
            string prompt1 = $@"
                        You are a product assistant. From the user query, extract:
                        - Product name (e.g., '6205' or '6205 N')
                        - Attribute name (e.g., 'width', 'height', 'bore diameter', 'outside diameter')

                        Known products: 6205, 6205 N
                        Known attributes: Width, Outside diameter, Bore diameter, 

                        If not found, return 'unknown' for that part.
                        Query: {query}

                        Output as JSON: {{ ""product"": ""..."", ""attribute"": ""..."" }}
                        ";

            string prompt = $@"
                        You are a product assistant. From the user query, extract:
                        - Product name (e.g., '6205' or '6205 N')
                        - Attribute name (e.g., 'width', 'height', 'bore diameter', 'outside diameter', or any other attribute present in the product datasheet)

                        Known products: 6205, 6205 N
                        Query: {query}

                        Respond ONLY with the following JSON format, with no extra text, spaces, or formatting:
                        {{""product"": ""..."", ""attribute"": ""...""}}
                        ";


            ChatCompletionsOptions chatOptions = new ChatCompletionsOptions
            {
                Temperature = 0.0f
            };
            chatOptions.Messages.Add(new ChatMessage(ChatRole.System, prompt));


            Response<ChatCompletions> response = await _client.GetChatCompletionsAsync(_deploymentName,chatOptions);
            string? rawContent = response.Value.Choices[0].Message?.Content;

            //I am prininting the raw response for debugging purposes
            Console.WriteLine($"Raw OpenAI Response: {rawContent}");

            string output = rawContent?.Trim() ?? "{}";
            //string output = response.Value.Choices[0].Message?.Content?.Trim() ?? "{}";

            // Remove any non-JSON characters from the start
            output = Regex.Replace(output, @"^[^[{]*", "");
            // Ensure it ends with a valid JSON closing
            output = Regex.Replace(output, @"[^}\]]*$", "");

            if (string.IsNullOrEmpty(output) || (!output.StartsWith("{") && !output.StartsWith("[")))
            {
                output = "{}";
            }

            try
            {
                // Parse JSON output
                JsonDocument jsonDoc = JsonDocument.Parse(output);
                string? product = jsonDoc.RootElement.GetProperty("product").GetString();
                string? attribute = jsonDoc.RootElement.GetProperty("attribute").GetString();

                // Validate against known data
                if (!new[] { "6205", "6205 n" }.Contains(product?.ToLower()))
                    product = "unknown";
                //if (!new[] { "width", "outside diameter", "bore diameter" }.Contains(attribute?.ToLower()))
                //    attribute = "unknown";

                return (product, attribute);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Parsing Error: {ex.Message}");
                return ("unknown", "unknown"); ;
            }
            
        }
    }
}
