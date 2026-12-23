using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class EducationService(PortfolioSource source)
{
    public Task<List<EducationModel>> GetEducationsAsync() =>
        source.ReadAsync<EducationModel>("educations", item => item.Id);

    public async Task<EducationModel?> GetEducationByIdAsync(int id) =>
        (await GetEducationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
