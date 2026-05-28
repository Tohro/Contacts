using Contacts.Models;

namespace Contacts.Domain.UseCases.DeleteContact
{
    public interface IDeleteContactStorage : IStorage
    {
        Task<Contact?> DeleteContactAsync(Guid id, CancellationToken cancellationToken);
    }
}
