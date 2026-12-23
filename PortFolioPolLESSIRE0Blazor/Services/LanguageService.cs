using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class LanguageService(PortfolioSource source)
{
    public Task<List<LanguageModel>> GetLanguagesAsync() =>
        source.ReadAsync<LanguageModel>("languages", item => item.Id);

    public async Task<LanguageModel?> GetLanguageByIdAsync(int id) =>
        (await GetLanguagesAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
