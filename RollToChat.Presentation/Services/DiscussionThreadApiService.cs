using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class DiscussionThreadApiService
{
    private string UrlPath(int topicId, int threadId) => $"api/topics/{topicId}/threads/{threadId}";
    private string UrlPath(int topicId) => $"api/topics/{topicId}/threads";

    private readonly IApiClient _apiClient;
    public DiscussionThreadApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<DiscussionThreadDto>> GetThreadsByTopicAsync(int topicId)
    {
        var discussionThreads = await _apiClient.ApiGetAsync<List<DiscussionThreadDto>>(UrlPath(topicId));
        if (discussionThreads == null)
            return new List<DiscussionThreadDto>();
        return discussionThreads;
    }

    public async Task SaveNewDiscussionThreadAsync(int topicId, DiscussionThreadDto dto)
    {
        await _apiClient.ApiPostAsync(UrlPath(topicId), dto);
    }

    public async Task UpdateDiscussionThreadAsync(int topicId, int threadId, DiscussionThreadDto dto)
    {
        await _apiClient.ApiPutAsync(UrlPath(topicId, dto.Id), dto);
    }

    public async Task DeleteDiscussionThreadAsync(int topicId, int threadId)
    {
        await _apiClient.ApiDeleteAsync(UrlPath(topicId, threadId));
    }
}
