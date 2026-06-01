using Microsoft.AspNetCore.Identity;
using RollToChat.Presentation.Api;
using RollToChat.Presentation.Data;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class UserService
{
    private readonly UserManager<ForumUser> _userManager;
    private readonly IApiClient _apiClient;

    public UserService(UserManager<ForumUser> userManager, IApiClient apiClient)
    {
        _userManager = userManager;
        _apiClient = apiClient;
    }

    public async Task<ForumUser> GetUserAsync(string userId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ForumUser>> GetAllUsersAsync()
    {
        //return await _userManager.Users.ToList();
        throw new NotImplementedException();
    }

    public async Task CreateUserAsync(ForumUser user, string password)
    {
        // Should create via Identity then sync to API
        throw new NotImplementedException();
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
