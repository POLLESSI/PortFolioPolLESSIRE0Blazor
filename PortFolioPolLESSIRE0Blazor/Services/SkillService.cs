using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class SkillService(PortfolioSource source)
{
    public Task<List<SkillModel>> GetSkillsAsync() =>
        source.ReadAsync<SkillModel>("skills", item => item.Id);

    public async Task<SkillModel?> GetSkillByIdAsync(int id) =>
        (await GetSkillsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
