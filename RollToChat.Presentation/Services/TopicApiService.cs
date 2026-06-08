using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class TopicApiService
{
    private string UrlPath(int topicId) => $"api/topics/{topicId}";
    private string UrlPath() => "api/topics";

    private readonly IApiClient _apiClient;
    public TopicApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<TopicZoneDto>> GetAllTopicsAsync()
    {
        var topics = await _apiClient.ApiGetAsync<List<TopicZoneDto>>(UrlPath());
        if (topics == null)
            return new List<TopicZoneDto>();
        return topics;
    }


    public async Task SaveNewTopicAsync(TopicZoneDto dto)
    {
        await _apiClient.ApiPostAsync(UrlPath(), dto);
    }

    public async Task UpdateTopicAsync(TopicZoneDto dto)
    {
        await _apiClient.ApiPutAsync(UrlPath(dto.Id), dto);
    }

    public async Task DeleteTopicAsync(int topicId)
    {
        await _apiClient.ApiDeleteAsync(UrlPath(topicId));
    }

}
