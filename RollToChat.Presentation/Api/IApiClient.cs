
namespace RollToChat.Presentation.Api
{
    public interface IApiClient
    {
        Task ApiDeleteAsync(string urlPath);
        Task<T> ApiGetAsync<T>(string urlPath);
        Task ApiPostAsync<T>(string urlPath, T data);
        Task ApiPutAsync<T>(string urlPath, T data);
    }
}