using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class CertificationService(HttpClient client)
{
    public Task<List<CertificationModel>> GetCertificationsAsync() =>
        PortfolioJson.ReadAsync<CertificationModel>(client, "data/certifications.json", item => item.Id);

    public async Task<CertificationModel?> GetCertificationByIdAsync(int id) =>
        (await GetCertificationsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
