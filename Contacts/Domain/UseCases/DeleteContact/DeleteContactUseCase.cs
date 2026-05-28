using Contacts.Domain.UseCases.CreateContact;
using Contacts.Models;

namespace Contacts.Domain.UseCases.DeleteContact
{
    public class DeleteContactUseCase(
        ILogger<DeleteContactUseCase> logger,
        IUnitOfWork unitOfWork)
    {
        public async Task<Contact?> DeleteContactAsync(Guid id, CancellationToken cancellationToken)
        {
            await using var scope = await unitOfWork.StartScope(cancellationToken);

            var contactStorage = scope.GetStorage<IDeleteContactStorage>();

            var contactDeleted = await contactStorage.DeleteContactAsync(
                id,
                cancellationToken);

            await scope.Commit(cancellationToken);

            return contactDeleted;
        }
    }
}
