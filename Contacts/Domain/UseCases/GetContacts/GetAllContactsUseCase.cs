using Contacts.Models;

namespace Contacts.Domain.UseCases.GetContacts
{
    public class GetAllContactsUseCase(
        ILogger<GetAllContactsUseCase> logger,
        IUnitOfWork unitOfWork)
    {
        public async Task<IEnumerable<Contact>> GetAllContactsAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Начато выполнение запроса GetAllContactsAsync.");

            await using var scope = await unitOfWork.StartScope(cancellationToken);
            logger.LogDebug("Открыт UnitOfWork scope.");

            var allContactsStorage = scope.GetStorage<IGetAllContactsStorage>();
            logger.LogDebug("Получено хранилище IGetAllContactsStorage.");

            var allContacts = await allContactsStorage.GetAllContactsAsync(cancellationToken);
            logger.LogInformation("Получено {Count} контактов.", allContacts?.Count() ?? 0);

            await scope.Commit(cancellationToken);
            logger.LogDebug("Коммит транзакции завершён.");

            logger.LogInformation("Запрос GetAllContactsAsync успешно обработан.");
            return allContacts != null ? allContacts: Enumerable.Empty<Contact>();
        }
    }
}
