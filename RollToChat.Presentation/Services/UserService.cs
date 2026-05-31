using RollToChat.Presentation.Api;
using RollToChat.Presentation.DTO;

namespace RollToChat.Presentation.Services
{
    public class UserService
    {
        private readonly IApiClient _apiClient;
        public UserService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }
    }
}
