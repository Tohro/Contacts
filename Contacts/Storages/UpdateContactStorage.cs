using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Models;
using Contacts.Storage;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Contacts.Storages
{
    public class UpdateContactStorage(DbContextContacts context) : IUpdateContactStorage
    {
        public async Task<Contact?> UpdateContactAsync(Guid id, string Name, string MobilePhone, string JobTitle, DateTime BirthDate, CancellationToken cancellationToken)
        {
            var contact = await context.Contacts
                .FirstOrDefaultAsync(l => l.ID == id, cancellationToken);

            if (contact == null)
                return null;

            contact.Name = Name;
            contact.MobilePhone = MobilePhone;
            contact.JobTitle = JobTitle;
            contact.BirthDate = BirthDate;
            
            await context.SaveChangesAsync(cancellationToken);

            return contact;
        }

    }
}
