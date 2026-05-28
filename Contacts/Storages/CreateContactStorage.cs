using Contacts.Domain.UseCases.CreateContact;
using Contacts.Models;
using Contacts.Storage;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Contacts.Storages
{
    public class CreateContactStorage(DbContextContacts context) : ICreateContactStorage
    {
        public async Task<Contact> CreateContacAsync(string Name, string MobilePhone, string JobTitle, DateTime BirthDate, CancellationToken cancellationToken)
        {
            var contact = new Contact
            {
                ID = Guid.NewGuid(),
                Name = Name,
                MobilePhone = MobilePhone,
                JobTitle = JobTitle,
                BirthDate = BirthDate
            };

            context.Contacts.Add(contact);
            await context.SaveChangesAsync(cancellationToken);

            return contact;
        }
    }
}
