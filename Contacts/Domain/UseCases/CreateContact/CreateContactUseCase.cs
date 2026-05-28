using Contacts.Domain;
using Contacts.Models;

namespace Contacts.Domain.UseCases.CreateContact
{
    public class CreateContactUseCase(
        ILogger<CreateContactUseCase> logger,
        IUnitOfWork unitOfWork)
    {
        public async Task<Contact> CreateContactAsync(string Name, string MobilePhone, string JobTitle, DateTime BirthDate, CancellationToken cancellationToken)
        {
            await using var scope = await unitOfWork.StartScope(cancellationToken);

            var contactStorage = scope.GetStorage<ICreateContactStorage>();

            var contactCreated = await contactStorage.CreateContacAsync(
                Name,
                MobilePhone,
                JobTitle,
                BirthDate,
                cancellationToken);

            await scope.Commit(cancellationToken);

            return contactCreated;
        }

    }
}
