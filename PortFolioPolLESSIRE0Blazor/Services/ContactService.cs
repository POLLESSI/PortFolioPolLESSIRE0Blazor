using PortFolioPolLESSIRE0Blazor.Models;

namespace PortFolioPolLESSIRE0Blazor.Services;

public class ContactService(HttpClient client)
{
    public Task<List<ContactModel>> GetContactsAsync() =>
        PortfolioJson.ReadAsync<ContactModel>(client, "data/contacts.json", item => item.Id);

    public async Task<ContactModel?> GetContactByIdAsync(int id) =>
        (await GetContactsAsync()).FirstOrDefault(item => item.Id == id);
}

// Copyright https://github.com/POLLESSI
