using System.Text.Json;
using System.Text.Json.Serialization;
using PortFolioPolLESSIRE0Blazor.Models;
using PortFolioPolLESSIRE0Blazor.Services;

internal static class ContactExport
{
    private static readonly JsonSerializerOptions Options = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    internal static byte[] Project(byte[] input)
    {
        var rows = JsonSerializer.Deserialize<List<ContactModel>>(input, Options)
            ?? throw new InvalidDataException("Tableau de contacts attendu.");
        var selected = PublicContacts.SelectPublic(rows);
        // Keep this list explicit even if the application model grows.
        return JsonSerializer.SerializeToUtf8Bytes(selected.Select(x => new
        {
            x.Id, x.Type, x.Status, x.IsPublic, x.Website, x.Name, x.Email, x.Phone
        }).ToArray());
    }
}
