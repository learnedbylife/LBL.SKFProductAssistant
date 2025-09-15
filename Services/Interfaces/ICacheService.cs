namespace SKFProductAssistant.Services.Interfaces
{
    public interface ICacheService
    {
        Task<string> GetOrSetAsync(string key, Func<Task<string>> valueFactory, TimeSpan? expiry = null);
    }
}
