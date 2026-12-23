using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class CertificationService(PortfolioSource source)
{
    public Task<List<CertificationModel>> GetCertificationsAsync() =>
        source.ReadAsync<CertificationModel>("certifications", item => item.Id);

    public async Task<CertificationModel?> GetCertificationByIdAsync(int id) =>
        (await GetCertificationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
