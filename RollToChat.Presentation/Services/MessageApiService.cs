using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class MessageApiService
{
    private string UriPath(string userId) => $"api/users/{userId}/messages";
    private string UriPath(string userId, int conversationId) => $"api/users/{userId}/messages/conversation/{conversationId}";

    private readonly IApiClient _apiClient;
    public MessageApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<PrivateMessageDto>> GetByConversationAsync(string userId, int conversationId)
    {
        var messages = await _apiClient.ApiGetAsync<List<PrivateMessageDto>>(UriPath(userId, conversationId));
        if (messages == null)
            return new List<PrivateMessageDto>();
        return messages;
    }

    public async Task SaveNewMessageAsync(string userId, PrivateMessageDto dto)
    {
        await _apiClient.ApiPostAsync(UriPath(userId), dto);
    }

    public async Task UpdateMessageAsync(PrivateMessageDto dto)
    {
        await _apiClient.ApiPutAsync(UriPath(dto.SenderId), dto);
    }

}
