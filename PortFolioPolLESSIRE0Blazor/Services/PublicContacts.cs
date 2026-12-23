using System.IO;
using System.Net.Mail;
using PortFolioPolLESSIRE0Blazor.Enums;
using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

// Shared by the site, CheckPortfolio and the Pages data preparation tool.
internal static class PublicContacts
{
    internal static List<ContactModel> SelectPublic(IEnumerable<ContactModel> rows)
    {
        var ids = new HashSet<int>();
        var result = new List<ContactModel>();
        foreach (var row in rows)
        {
            if (row is null || row.Id < 1 || !ids.Add(row.Id) || string.IsNullOrWhiteSpace(row.Name))
                throw new InvalidDataException("Contact absent, sans nom ou identifiant invalide ou dupliqué.");
            if (!Enum.IsDefined(row.Type) || !Enum.IsDefined(row.Status))
                throw new InvalidDataException($"Contact {row.Id} — type ou statut invalide.");
            if (!row.IsPublic) continue;

            bool personal = row.Id == 1;
            if (personal)
            {
                if (row.Type != ContactType.Personal ||
                    !string.Equals(row.Name.Trim(), "Pol Lessire", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("La fiche 1 est réservée au propriétaire du portfolio.");
            }
            else if (row.Type is not (ContactType.Employer or ContactType.School or ContactType.TrainingCenter))
                throw new InvalidDataException($"Contact {row.Id} — catégorie non autorisée pour la publication.");

            bool closed = row.Status == OrganizationStatus.CeasedActivity;
            string email = closed ? "" : row.Email?.Trim() ?? "";
            string phone = personal || closed ? "" : row.Phone?.Trim() ?? "";
            string? website = personal || closed ? null : row.Website?.Trim();
            if (email.Length > 0 && (!MailAddress.TryCreate(email, out var address) || address.Address != email))
                throw new InvalidDataException($"Contact {row.Id} — adresse e-mail invalide.");
            if (phone.Length > 0 && TelephoneLink(phone) is null)
                throw new InvalidDataException($"Contact {row.Id} — numéro international attendu.");
            if (!string.IsNullOrEmpty(website) && (!Uri.TryCreate(website, UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 || uri.Host.Length == 0))
                throw new InvalidDataException($"Contact {row.Id} — lien HTTPS invalide.");

            result.Add(new ContactModel {
                Id = row.Id, Name = row.Name.Trim(), Type = row.Type, Status = row.Status,
                IsPublic = true, Email = email, Phone = phone, Website = website
            });
        }
        return result.OrderBy(x => x.Id).ToList();
    }

    internal static string? TelephoneLink(string phone)
    {
        string number = phone.Replace(" ", "").Replace("-", "").Replace(".", "");
        if (number.StartsWith("00", StringComparison.Ordinal)) number = "+" + number[2..];
        if (number.Length is < 8 or > 16 || number[0] != '+' || number[1] == '0' ||
            !number[1..].All(char.IsAsciiDigit)) return null;
        return "tel:" + number;
    }
}
