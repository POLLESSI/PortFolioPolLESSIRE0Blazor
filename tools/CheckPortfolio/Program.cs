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
              Func<T, bool>? validDates = null) where T : class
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
            if (validDates != null && !validDates(row))
                throw new InvalidDataException($"Fiche {id(row)}, dates absentes ou inversées.");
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
Check<ProjectModel>("projects", x => x.Id, x => x.Name, x => x.StartDate != default && x.EndDate >= x.StartDate);
Check<SkillModel>("skills", x => x.Id, x => x.Name);
Check<ExperienceModel>("experiences", x => x.Id, x => x.Company, x => x.StartDate != default && x.EndDate >= x.StartDate);
Check<LanguageModel>("languages", x => x.Id, x => x.Name);
Check<EducationModel>("educations", x => x.Id, x => x.School, x => x.StartDate != default && x.EndDate >= x.StartDate);
Check<CertificationModel>("certifications", x => x.Id, x => x.Name, x => x.LicenceDate != default);
Check<ContactModel>("contacts", x => x.Id, x => x.Name);
Check<InterestModel>("interests", x => x.Id, x => x.Name);
if (total == 0) Console.Error.WriteLine("Attention, le portfolio ne contient aucune fiche.");
return errors == 0 ? 0 : 1;
