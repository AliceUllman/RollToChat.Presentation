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
            var friendships = await _apiClient.ApiGetAsync<List<FriendshipDto>>(UriPath(userId));
            if (friendships == null)
            {
                Test.msg("nullresponse");
                return new List<FriendshipDto>();
            }
            return friendships;
        }

        public async Task SaveNewFriendshipAsync(string userId, string friendId)
        {
            Test.msg("SaveNewFriendshipAsync used");
            await _apiClient.ApiPostAsync(UriPath(userId), friendId);
        }

        public async Task DeleteFriendshipAsync(string userId, string friendId)
        {
            await _apiClient.ApiDeleteAsync(UriPath(userId, friendId));
        }
    }
}
