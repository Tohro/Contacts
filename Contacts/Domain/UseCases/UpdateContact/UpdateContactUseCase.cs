using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Models;

namespace Contacts.Domain.UseCases.UpdateContact
{
    public class UpdateContactUseCase(
        ILogger<UpdateContactUseCase> logger,
        IUnitOfWork unitOfWork)
    {
        public async Task<Contact?> UpdateContactAsync(Guid Id, string Name, string MobilePhone, string JobTitle, DateTime BirthDate, CancellationToken cancellationToken)
        {

            await using var scope = await unitOfWork.StartScope(cancellationToken);

            var contactUpdateStorage = scope.GetStorage<IUpdateContactStorage>();

            var contactUpdated = await contactUpdateStorage.UpdateContactAsync(
                Id,
                Name,
                MobilePhone,
                JobTitle,
                BirthDate,
                cancellationToken);

            await scope.Commit(cancellationToken);

            return contactUpdated;
        }
    }
}
