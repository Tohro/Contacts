using Contacts.Models;

namespace Contacts.Domain.UseCases.UpdateContact
{
    public interface IUpdateContactStorage : IStorage
    {
        Task<Contact?> UpdateContactAsync(Guid id, string Name, string MobilePhone, string JobTitle, DateTime BirthDate, CancellationToken cancellationToken);
    }
}
