using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;
using System.ComponentModel.Design;
using System.Threading;

namespace RollToChat.Presentation.Services;

public class CommentApiService
{
    private string UrlPath() => $"api/comments";
    private string UrlPath(int commentId) => $"api/comments/{commentId}";
    private string UrlPathThread(int threadId) => $"api/comments/thread/{threadId}";

    private readonly IApiClient _apiClient;
    public CommentApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    //GetAllCommentsAsync
    public async Task<List<CommentDto>> GetCommentsByThreadAsync(int threadId)
    {
        var comments = await _apiClient.ApiGetAsync<List<CommentDto>>(UrlPathThread(threadId));
        if (comments == null)
            return new List<CommentDto>();
        return comments;
    }

    public async Task<List<CommentDto>> GetAllCommentsAsync()
    {
        return await _apiClient.ApiGetAsync<List<CommentDto>>(UrlPath());
    }

    public async Task SaveNewCommentAsync(CommentDto dto)
    {
        await _apiClient.ApiPostAsync(UrlPath(), dto);
    }

    public async Task UpdateCommentAsync(CommentDto dto)
    {
        await _apiClient.ApiPutAsync(UrlPath(), dto);
    }

    public async Task DeleteCommentAsync(int commentId)
    {
        await _apiClient.ApiDeleteAsync(UrlPath(commentId));
    }
}
