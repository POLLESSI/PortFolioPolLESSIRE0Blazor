using System.Text.Json;
using System.Text.Json.Serialization;
using PortFolioPolLESSIRE0Blazor.Models;

if (args.Length != 1) throw new ArgumentException("Indiquez le dossier data.");
var options = new JsonSerializerOptions
{
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
};
int total = 0, errors = 0;
void Check<T>(string name, Func<T, int> id, Func<T, string?> label,
              Func<T, bool>? validFields = null) where T : class
{
    try
    {
        using var stream = File.OpenRead(Path.Combine(args[0], name + ".json"));
        var rows = JsonSerializer.Deserialize<List<T>>(stream, options)
                   ?? throw new InvalidDataException("Tableau attendu");
        var ids = new HashSet<int>();
        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (row is null || id(row) < 1 || !ids.Add(id(row)))
                throw new InvalidDataException($"Fiche {i+1}, Id absent, invalide ou dupliqué.");
            if (string.IsNullOrWhiteSpace(label(row)))
                throw new InvalidDataException($"Fiche {id(row)}, libellé absent.");
            if (validFields != null && !validFields(row))
                throw new InvalidDataException($"Fiche {id(row)}, vérifier les dates, le domaine de compétence ou le lien HTTPS.");
        }
        total += rows.Count;
        Console.WriteLine($"{name}.json  {rows.Count} fiche(s)");
    }
    catch (Exception e) when (e is IOException or JsonException or InvalidDataException)
    {
        errors++;
        Console.Error.WriteLine($"{name}.json — {e.Message}");
    }
}
Check<ProjectModel>("projects", x => x.Id, x => x.Name, x => (!x.StartDate.HasValue || x.StartDate.Value != default)
    && (!x.EndDate.HasValue || (x.StartDate.HasValue && x.EndDate.Value >= x.StartDate.Value))
    && (string.IsNullOrWhiteSpace(x.URL) || (Uri.TryCreate(x.URL, UriKind.Absolute, out var u) && u.Scheme == "https")));
Check<SkillModel>("skills", x => x.Id, x => x.Name, x => !string.IsNullOrWhiteSpace(x.Level));
Check<ExperienceModel>("experiences", x => x.Id, x => x.Company, x => x.StartDate != default && x.EndDate >= x.StartDate);
Check<LanguageModel>("languages", x => x.Id, x => x.Name);
Check<EducationModel>("educations", x => x.Id, x => x.School, x => x.StartDate != default && x.EndDate >= x.StartDate);
Check<CertificationModel>("certifications", x => x.Id, x => x.Name, x => x.LicenceDate != default);
try
{
    total += ContactChecks.Run(Path.Combine(args[0], "contacts.json"));
}
catch (Exception e) when (e is IOException or JsonException or InvalidDataException)
{
    errors++;
    Console.Error.WriteLine($"contacts.json — {e.Message}");
}
Check<InterestModel>("interests", x => x.Id, x => x.Name);
if (total == 0) Console.Error.WriteLine("Attention, le portfolio ne contient aucune fiche.");
return errors == 0 ? 0 : 1;
