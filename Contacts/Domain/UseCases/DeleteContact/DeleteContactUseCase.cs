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
            logger.LogInformation("Начато выполнение запроса DeleteContactAsync.");

            await using var scope = await unitOfWork.StartScope(cancellationToken);
            logger.LogDebug("Открыт UnitOfWork scope.");

            var contactStorage = scope.GetStorage<IDeleteContactStorage>();
            logger.LogDebug("Получено хранилище IDeleteContactStorage.");

            var contactDeleted = await contactStorage.DeleteContactAsync(
                id,
                cancellationToken);
            logger.LogInformation(contactDeleted == null? "Контакт не найден" : "Контакт удален");

            await scope.Commit(cancellationToken);
            logger.LogInformation("Запрос GetAllContactsAsync успешно обработан.");

            return contactDeleted;
        }
    }
}
