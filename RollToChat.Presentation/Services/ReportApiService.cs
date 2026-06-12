using RollToChat.Presentation.Api;
using RollToChat.Presentation.Dto;

namespace RollToChat.Presentation.Services;

public class ReportApiService
{
    private string UriPath() => $"api/reports";
    private string UriPath(int reportId) => $"api/reports/{reportId}";

    private readonly IApiClient _apiClient;
    public ReportApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ReportDto>> GetAllReportsAsync()
    {
        var reports = await _apiClient.ApiGetAsync<List<ReportDto>>(UriPath());
        if (reports == null)
            return new List<ReportDto>();
        return reports;
    }

    public async Task MakeNewReportAsync(ReportDto dto)
    {
        await _apiClient.ApiPostAsync(UriPath(), dto);
    }

    public async Task DeleteReportAsync(int Id)
    {
        await _apiClient.ApiDeleteAsync(UriPath(Id));
    }
}
