using PortFolioPolLESSIRE0Blazor.Enums;

namespace PortFolioPolLESSIRE0Blazor.Models
{
    public class ContactModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Website { get; set; }
        public ContactType Type { get; set; } = ContactType.Unknown;
        public OrganizationStatus Status { get; set; } = OrganizationStatus.Unknown;
        public bool IsPublic { get; set; } = false;
    }
}
























//Copyrite https://github.com/POLLESSI