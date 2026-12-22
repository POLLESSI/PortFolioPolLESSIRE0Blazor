using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class SkillService(HttpClient client)
{
    public Task<List<SkillModel>> GetSkillsAsync() =>
        PortfolioJson.ReadAsync<SkillModel>(client, "data/skills.json", item => item.Id);

    public async Task<SkillModel?> GetSkillByIdAsync(int id) =>
        (await GetSkillsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
