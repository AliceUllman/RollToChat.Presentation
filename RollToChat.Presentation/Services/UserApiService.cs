using Microsoft.AspNetCore.Identity;
using RollToChat.Presentation.Api;
using RollToChat.Presentation.Data;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class UserApiService
{
    private string UrlPath(string userId) => $"api/users/{userId}";
    private string UrlPath() => "api/users";

    private readonly IApiClient _apiClient;

    public UserApiService(UserManager<ForumUser> userManager, IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<UserDto?> GetUserAsync(string userId)
    {
        var user = await _apiClient.ApiGetAsync<UserDto>(UrlPath(userId));
        if(user == null)
        {
            return null;
        }

        return user;
    }

    public async Task<List<UserDto>> GetAllUsersAsync()//is this right?
    {
        return await _apiClient.ApiGetAsync<List<UserDto>>(UrlPath());
    }

    public async Task CreateUserAsync(UserDto user)
    {
        await _apiClient.ApiPostAsync(UrlPath(), user);
    }

    public async Task UpdateUserAsync(ForumUser user)
    {
        // Should update via Identity then sync to API
        throw new NotImplementedException();
    }

    public async Task DeleteUserAsync(string userId)
    {
        // Should delete via Identity then sync to API
        throw new NotImplementedException();
    }
}
