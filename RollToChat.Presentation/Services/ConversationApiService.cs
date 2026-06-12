using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class ConversationApiService
{
    private string UriPath(string userId) => $"api/users/{userId}/conversations";
    private string UriPath(string userId, int conversationId) => $"api/users/{userId}/conversations/{conversationId}";

    private readonly IApiClient _apiClient;
    public ConversationApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ConversationDto>> GetConversationsAsync(string userId)
    {
        var conversations = await _apiClient.ApiGetAsync<List<ConversationDto>>(UriPath(userId));
        if (conversations == null)
            return new List<ConversationDto>();
        return conversations;
    }

    public async Task SaveNewConversationAsync(string userId, ConversationDto dto)
    {
        await _apiClient.ApiPostAsync(UriPath(userId), dto);
    }

    public async Task UpdateConversationAsync(string userId, ConversationDto dto)
    {
        await _apiClient.ApiPostAsync(UriPath(userId, dto.Id), dto);
    }
}
