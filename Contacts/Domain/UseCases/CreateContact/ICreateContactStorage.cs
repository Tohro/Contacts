using Contacts.Domain;
using Contacts.Models;

namespace Contacts.Domain.UseCases.CreateContact
{
    public interface ICreateContactStorage : IStorage
    {
        Task<Contact> CreateContacAsync(string Name, string MobilePhone, string JobTitle, DateTime BirthDate,CancellationToken cancellationToken);
    }
}