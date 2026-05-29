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
            logger.LogInformation("Начато выполнение запроса CreateContactAsync.");

            await using var scope = await unitOfWork.StartScope(cancellationToken);
            logger.LogDebug("Открыт UnitOfWork scope.");

            var contactStorage = scope.GetStorage<ICreateContactStorage>();
            logger.LogDebug("Получено хранилище ICreateContactStorage.");

            var contactCreated = await contactStorage.CreateContacAsync(
                Name,
                MobilePhone,
                JobTitle,
                BirthDate,
                cancellationToken);
            logger.LogInformation("Контакт создан.");

            await scope.Commit(cancellationToken);
            logger.LogInformation("Запрос CreateContactAsync успешно обработан.");

            return contactCreated;
        }

    }
}
