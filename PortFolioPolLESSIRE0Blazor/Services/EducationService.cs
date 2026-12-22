using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class EducationService(HttpClient client)
{
    public Task<List<EducationModel>> GetEducationsAsync() =>
        PortfolioJson.ReadAsync<EducationModel>(client, "data/educations.json", item => item.Id);

    public async Task<EducationModel?> GetEducationByIdAsync(int id) =>
        (await GetEducationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
