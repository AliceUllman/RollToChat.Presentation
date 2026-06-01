using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services
{
    public class FriendService
    {
        private string UriPath(string userId) => $"api/users/{userId}/friends";
        private string UriPath(string userId, string friendId) => $"api/users/{userId}/friends/{friendId}";

        private readonly IApiClient _apiClient;
        public FriendService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }
        public async Task<List<FriendshipDto>> GetUserFriendsAsync(string userId)
        {
            return await _apiClient.GetAsync<List<FriendshipDto>>(UriPath(userId));
        }

        public async Task SaveNewFriendshipAsync(string userId, string friendId)
        {
            await _apiClient.PostAsync(UriPath(userId), friendId);
        }

        public async Task DeleteFriendshipAsync(string userId, string friendId)
        {
            await _apiClient.DeleteAsync(UriPath(userId, friendId));
        }
    }
}
