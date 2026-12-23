using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class InterestService(PortfolioSource source)
{
    public Task<List<InterestModel>> GetInterestsAsync() =>
        source.ReadAsync<InterestModel>("interests", item => item.Id);

    public async Task<InterestModel?> GetInterestByIdAsync(int id) =>
        (await GetInterestsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
