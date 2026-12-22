using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ExperienceService(HttpClient client)
{
    public Task<List<ExperienceModel>> GetExperiencesAsync() =>
        PortfolioJson.ReadAsync<ExperienceModel>(client, "data/experiences.json", item => item.Id);

    public async Task<ExperienceModel?> GetExperienceByIdAsync(int id) =>
        (await GetExperiencesAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
