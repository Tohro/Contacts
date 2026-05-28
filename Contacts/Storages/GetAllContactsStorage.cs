using Contacts.Domain.UseCases.GetContacts;
using Contacts.Models;
using Contacts.Storage;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Storages
{
    public class GetAllContactsStorage(DbContextContacts context) : IGetAllContactsStorage
    {
        public async Task<IEnumerable<Contact>> GetAllContactsAsync(CancellationToken cancellationToken)
        {
            var allContacts = await context.Contacts
           .AsNoTracking()
           .ToListAsync(cancellationToken);

            return allContacts.Select(data =>
            {
                return new Contact()
                {
                    ID = data.ID,
                    Name = data.Name,
                    MobilePhone = data.MobilePhone,
                    JobTitle = data.JobTitle,
                    BirthDate = data.BirthDate
                };
            });
        }
    }
}
