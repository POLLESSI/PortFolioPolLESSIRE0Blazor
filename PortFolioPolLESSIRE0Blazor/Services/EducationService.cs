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

        // Deux exceptions d'affichage, sans modifier les dates des formations.
        const int technofuturId = 13, eicaId = 12;
        const int celorId = 5, brigadeId = 8;
        MoveRelative(ordered, technofuturId, eicaId, after: false);
        MoveRelative(ordered, celorId, brigadeId, after: true);
        return ordered;
    }

    private static void MoveRelative(List<EducationModel> rows, int id, int anchorId, bool after)
    {
        var item = rows.Find(row => row.Id == id);
        var anchor = rows.Find(row => row.Id == anchorId);
        if (item is null || anchor is null)
            return;

        rows.Remove(item);
        var index = rows.IndexOf(anchor);
        rows.Insert(after ? index + 1 : index, item);
    }

    public async Task<EducationModel?> GetEducationByIdAsync(int id) =>
        (await GetEducationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
