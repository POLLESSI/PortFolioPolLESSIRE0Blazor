using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ProjectService(HttpClient client)
{
    public Task<List<ProjectModel>> GetProjectsAsync() =>
        PortfolioJson.ReadAsync<ProjectModel>(client, "data/projects.json", item => item.Id);

    public async Task<ProjectModel?> GetProjectByIdAsync(int id) =>
        (await GetProjectsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
