
namespace RollToChat.Presentation.Api
{
    public interface IApiClient
    {
        Task DeleteAsync(string urlPath);
        Task<T> GetAsync<T>(string urlPath);
        Task PostAsync<T>(string urlPath, T data);
        Task PutAsync<T>(string urlPath, T data);
    }
}