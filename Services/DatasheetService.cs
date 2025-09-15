using Microsoft.Extensions.Configuration;
using SKFProductAssistant.Models;
using SKFProductAssistant.Services.Interfaces;
using System.Text.Json;

namespace SKFProductAssistant.Services
{
    public class DatasheetService:IDatasheetService
    {
        private readonly Dictionary<string, string> _datasheetPaths;
        private readonly Dictionary<string, ProductDatasheet> _loadedDatasheets = new();

        public DatasheetService(IConfiguration configuration)
        {
            _datasheetPaths = configuration.GetSection("DatasheetPaths").Get<Dictionary<string, string>>();
            LoadDatasheets();
        }

        private void LoadDatasheets()
        {
            foreach (KeyValuePair<string, string> kvp in _datasheetPaths)
            {
                Console.WriteLine($"Attempting to load: {kvp.Key} from {kvp.Value}");
                string json = File.ReadAllText(kvp.Value);
                Console.WriteLine($"Raw JSON content length: {json.Length}");
                try
                {
                    ProductDatasheet? datasheet = JsonSerializer.Deserialize<ProductDatasheet>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        AllowTrailingCommas = true,
                        ReadCommentHandling = JsonCommentHandling.Skip
                    });
                    if (datasheet == null)
                    {
                        Console.WriteLine($"Deserialization failed for {kvp.Key}, datasheet is null.");
                    }
                    else
                    {
                        Console.WriteLine($"Loaded {kvp.Key} with {datasheet.Dimensions?.Count ?? 0} dimensions.");
                    }
                    _loadedDatasheets[kvp.Key.ToLower()] = datasheet;
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"JSON Deserialization Error for {kvp.Key}: {ex.Message}");
                }
            }
            Console.WriteLine($"Total datasheets loaded: {_loadedDatasheets.Count}");
        }

        public string GetAttribute(string productName, string attributeName)
        {
            Console.WriteLine($"Looking for product: '{productName}', attribute: '{attributeName}'");
            productName = productName?.Trim().ToLower();
            if (!_loadedDatasheets.TryGetValue(productName, out ProductDatasheet? datasheet))
            {
                Console.WriteLine($"Product '{productName}' not found in {_loadedDatasheets.Keys}");
                return null;
            }

            Console.WriteLine($"Dimensions count: {datasheet.Dimensions?.Count ?? 0}");
            foreach (Dimension dim in datasheet.Dimensions ?? new List<Dimension>())
            {
                Console.WriteLine($"Checking dimension: {dim.Name}, value: {dim.Value}{dim.Unit}");
                if (dim.Name.Equals(attributeName, StringComparison.OrdinalIgnoreCase))
                {
                    return $"{dim.Value}{dim.Unit}";
                }
            }
            Console.WriteLine("Attribute not found in dimensions.");
            return null;
        }
    }
}
