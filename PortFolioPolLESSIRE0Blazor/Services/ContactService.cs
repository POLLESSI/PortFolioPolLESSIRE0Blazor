using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ContactService(PortfolioSource source)
{
    public Task<List<ContactModel>> GetContactsAsync() =>
        source.ReadAsync<ContactModel>("contacts", item => item.Id);

    public async Task<List<ContactModel>> GetPublicContactsAsync() =>
        PublicContacts.SelectPublic(await GetContactsAsync());

    public async Task<ContactModel?> GetContactByIdAsync(int id) =>
        (await GetContactsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
