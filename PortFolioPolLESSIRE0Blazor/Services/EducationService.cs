using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class EducationService(PortfolioSource source)
{
    public async Task<List<EducationModel>> GetEducationsAsync()
    {
        var rows = await source.ReadAsync<EducationModel>("educations", item => item.Id);
        return rows.OrderByDescending(item => item.EndDate)
                   .ThenByDescending(item => item.StartDate)
                   .ThenByDescending(item => item.Id)
                   .ToList();
    }

    public async Task<EducationModel?> GetEducationByIdAsync(int id) =>
        (await GetEducationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
