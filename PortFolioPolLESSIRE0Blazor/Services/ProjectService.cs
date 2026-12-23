using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ProjectService(PortfolioSource source)
{
    public Task<List<ProjectModel>> GetProjectsAsync() =>
        source.ReadAsync<ProjectModel>("projects", item => item.Id);

    public async Task<ProjectModel?> GetProjectByIdAsync(int id) =>
        (await GetProjectsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
