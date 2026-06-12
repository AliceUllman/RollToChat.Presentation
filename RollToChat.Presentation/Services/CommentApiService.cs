using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;
using System.ComponentModel.Design;

namespace RollToChat.Presentation.Services;

public class CommentApiService
{
    private string UrlPath(int topicId, int threadId) => $"api/topics/{topicId}/threads/{threadId}/comments";
    private string UrlPath(int topicId, int threadId, int commentId) => $"api/topics/{topicId}/threads/{threadId}/comments/{commentId}";

    private readonly IApiClient _apiClient;
    public CommentApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    //GetAllCommentsAsync
    public async Task<List<CommentDto>> GetCommentsByThreadAsync(int topicId, int threadId)
    {
        var comments = await _apiClient.ApiGetAsync<List<CommentDto>>(UrlPath(topicId, threadId));
        if (comments == null)
            return new List<CommentDto>();
        return comments;
    }

    public async Task<List<CommentDto>> GetAllCommentsAsync()
    {
        return await _apiClient.ApiGetAsync<List<CommentDto>>(UrlPath(0, 0) + "/all");
    }

    public async Task SaveNewCommentAsync(int topicId, int threadId, CommentDto dto)
    {
        await _apiClient.ApiPostAsync(UrlPath(topicId, threadId), dto);
    }

    public async Task UpdateCommentAsync(int topicId, int threadId, CommentDto dto)
    {
        await _apiClient.ApiPutAsync(UrlPath(topicId, threadId, dto.Id), dto);
    }

    public async Task DeleteCommentAsync(int topicId, int threadId, int commentId)
    {
        await _apiClient.ApiDeleteAsync(UrlPath(topicId, threadId, commentId));
    }
}
