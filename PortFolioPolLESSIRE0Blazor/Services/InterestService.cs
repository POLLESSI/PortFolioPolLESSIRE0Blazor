using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class InterestService(HttpClient client)
{
    public Task<List<InterestModel>> GetInterestsAsync() =>
        PortfolioJson.ReadAsync<InterestModel>(client, "data/interests.json", item => item.Id);

    public async Task<InterestModel?> GetInterestByIdAsync(int id) =>
        (await GetInterestsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
