using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Models;
using Contacts.Storage;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Storages
{
    public class DeleteContactStorage(DbContextContacts context) : IDeleteContactStorage
    {
        public async Task<Contact?> DeleteContactAsync(Guid id, CancellationToken cancellationToken)
        {
            var contact = await context.Contacts.FindAsync(id,cancellationToken);

            if (contact == null) return null;

            context.Contacts.Remove(contact);
            await context.SaveChangesAsync(cancellationToken);

            return contact;
        }
    }
}
