namespace SKFProductAssistant.Services.Interfaces
{
    public interface IOpenAIService
    {
        Task<(string Product, string Attribute)> ExtractFromQueryAsync(string query);
    }
}
