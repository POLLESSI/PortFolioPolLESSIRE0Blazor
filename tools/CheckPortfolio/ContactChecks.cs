using System.Text;
using System.Text.Json;
using PortFolioPolLESSIRE0Blazor.Enums;
using PortFolioPolLESSIRE0Blazor.Models;

internal static class ContactChecks
{
    internal static int Run(string path)
    {
        CheckPolicy();
        var utf8 = new UTF8Encoding(false, true);
        byte[] source = utf8.GetBytes(File.ReadAllText(path, utf8));
        byte[] projected = ContactExport.Project(source);
        using var document = JsonDocument.Parse(source);
        var rows = JsonSerializer.Deserialize<List<ContactModel>>(projected)!;
        if (!projected.AsSpan().SequenceEqual(ContactExport.Project(projected)))
            throw new InvalidDataException("La seconde projection modifie les données publiques.");
        if (rows.Any(x => !x.IsPublic || (x.Id == 1 && x.Phone.Length != 0)))
            throw new InvalidDataException("Une coordonnée exclue subsiste dans l’export.");
        int count = document.RootElement.GetArrayLength();
        int closed = rows.Count(x => x.Status == OrganizationStatus.CeasedActivity);
        Console.WriteLine($"contacts.json  {count} fiche(s)");
        Console.WriteLine($"Pages — {rows.Count} fiche(s) publique(s), {rows.Count(x => x.Id != 1)} établissement(s), " +
            $"{closed} cessation(s), {rows.Count(x => x.Phone.Length > 0)} téléphone(s) professionnel(s).");
        Console.WriteLine("Tests de publication réussis. Téléphone personnel exclu de la fiche 1.");
        return count;
    }

    private static void CheckPolicy()
    {
        ContactModel[] sample = [
            new() { Id = 1, Name = "Pol Lessire", Type = ContactType.Personal,
                Phone = "+32000000000", Email = "me@example.org", IsPublic = true },
            new() { Id = 2, Name = "École", Type = ContactType.School,
                Phone = "0032 00 00 00 00", IsPublic = true },
            new() { Id = 3, Name = "Ancien employeur", Type = ContactType.Employer,
                Status = OrganizationStatus.CeasedActivity, Phone = "+32000000000",
                Email = "old@example.org", Website = "https://example.org", IsPublic = true },
            new() { Id = 4, Name = "Privé", Type = ContactType.Employer, IsPublic = false }
        ];
        byte[] Export() => ContactExport.Project(JsonSerializer.SerializeToUtf8Bytes(sample));
        var result = JsonSerializer.Deserialize<ContactModel[]>(Export())!;
        if (result.Length != 3 || result[0].Id != 1 || result[0].Phone != "" ||
            result[0].Email != sample[0].Email || result[1].Id != 2 || result[1].Phone != sample[1].Phone ||
            result[2].Id != 3 || result[2].Phone != "" || result[2].Email != "" || result[2].Website != null)
            throw new InvalidDataException("Échec du test de sélection des contacts.");
        sample[1].Status = (OrganizationStatus)999;
        try { Export(); }
        catch (InvalidDataException) { return; }
        throw new InvalidDataException("Un statut inconnu a été accepté.");
    }
}
