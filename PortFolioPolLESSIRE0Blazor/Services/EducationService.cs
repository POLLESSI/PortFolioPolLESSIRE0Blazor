using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class EducationService(PortfolioSource source)
{
    public async Task<List<EducationModel>> GetEducationsAsync()
    {
        var rows = await source.ReadAsync<EducationModel>("educations", item => item.Id);
        var ordered = rows.OrderByDescending(item => item.EndDate)
                          .ThenByDescending(item => item.StartDate)
                          .ThenByDescending(item => item.Id)
                          .ToList();

        // Afficher ITCAa - CELOR juste après la 1CHA, sans modifier les dates.
        const int celorId = 5;
        const int brigadeId = 8;
        var celor = ordered.Find(item => item.Id == celorId);
        var brigade = ordered.Find(item => item.Id == brigadeId);
        if (celor is not null && brigade is not null)
        {
            ordered.Remove(celor);
            ordered.Insert(ordered.IndexOf(brigade) + 1, celor);
        }

        return ordered;
    }

    public async Task<EducationModel?> GetEducationByIdAsync(int id) =>
        (await GetEducationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
