using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ExperienceService(PortfolioSource source)
{
    public Task<List<ExperienceModel>> GetExperiencesAsync() =>
        source.ReadAsync<ExperienceModel>("experiences", item => item.Id);

    public async Task<ExperienceModel?> GetExperienceByIdAsync(int id) =>
        (await GetExperiencesAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
