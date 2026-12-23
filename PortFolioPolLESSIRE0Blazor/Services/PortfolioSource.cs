using Microsoft.Extensions.Configuration;

namespace PortFolioPolLESSIRE0Blazor.Services;

// Empty configuration keeps GitHub Pages autonomous. Never mix API and file rows.
public sealed class PortfolioSource(HttpClient client, IConfiguration settings)
{
    internal Task<List<T>> ReadAsync<T>(string resource, Func<T, int> key) where T : class
    {
        string? endpoint = settings["Portfolio:ApiBaseUrl"]?.Trim();
        if (string.IsNullOrEmpty(endpoint))
            return PortfolioJson.ReadAsync(client, $"data/{resource}.json", key);

        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0
            || uri.Query.Length != 0 || uri.Fragment.Length != 0 || !endpoint.EndsWith("/api/", StringComparison.OrdinalIgnoreCase))
            throw new System.IO.InvalidDataException("Adresse API invalide. Indique une URL HTTPS terminée par /api/.");

        return PortfolioJson.ReadAsync(client, new Uri(uri, resource).AbsoluteUri, key);
    }
}
