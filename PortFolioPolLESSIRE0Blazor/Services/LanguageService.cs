using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class LanguageService(HttpClient client)
{
    public Task<List<LanguageModel>> GetLanguagesAsync() =>
        PortfolioJson.ReadAsync<LanguageModel>(client, "data/languages.json", item => item.Id);

    public async Task<LanguageModel?> GetLanguageByIdAsync(int id) =>
        (await GetLanguagesAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
