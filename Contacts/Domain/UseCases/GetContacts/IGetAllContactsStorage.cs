using Contacts.Models;

namespace Contacts.Domain.UseCases.GetContacts
{
    public interface IGetAllContactsStorage : IStorage
    {
        Task<IEnumerable<Contact>> GetAllContactsAsync(CancellationToken cancellationToken);
    }
}
