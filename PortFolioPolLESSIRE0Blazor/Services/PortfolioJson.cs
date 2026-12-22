using System.IO;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PortFolioPolLESSIRE0Blazor.Services;

internal static class PortfolioJson
{
    internal static async Task<List<T>> ReadAsync<T>(
        HttpClient client, string path, Func<T, int> key) where T : class
    {
        using var response = await client.GetAsync(path);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new InvalidDataException($"Fichier introuvable (404) : {path}.");
        if (!response.IsSuccessStatusCode)
            throw new InvalidDataException($"Erreur HTTP {(int)response.StatusCode} pour {path}.");

        var mime = response.Content.Headers.ContentType?.MediaType;
        if (string.Equals(mime, "text/html", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                $"Le serveur a renvoyé du HTML pour {path}. Vérifie sa présence sous wwwroot.");

        try
        {
            var rows = await response.Content.ReadFromJsonAsync<List<T>>()
                ?? throw new InvalidDataException($"Un tableau JSON est attendu dans {path}.");
            var ids = new HashSet<int>();
            foreach (var row in rows)
            {
                if (row is null)
                    throw new InvalidDataException($"Une ligne de {path} est nulle.");
                int id = key(row);
                if (id <= 0 || !ids.Add(id))
                    throw new InvalidDataException(
                        $"Chaque ligne de {path} doit avoir un Id positif unique. Valeur reçue : {id}.");
            }
            return rows;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(
                $"JSON invalide ou incompatible dans {path} (champ {ex.Path ?? "$"}). Vérifie le tableau et les dates ISO.", ex);
        }
    }
}
