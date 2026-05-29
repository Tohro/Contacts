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
            logger.LogInformation("Начато выполнение запроса UpdateContactAsync.");

            await using var scope = await unitOfWork.StartScope(cancellationToken);
            logger.LogDebug("Открыт UnitOfWork scope.");

            var contactUpdateStorage = scope.GetStorage<IUpdateContactStorage>();
            logger.LogDebug("Получено хранилище IUpdateContactStorage.");

            var contactUpdated = await contactUpdateStorage.UpdateContactAsync(
                Id,
                Name,
                MobilePhone,
                JobTitle,
                BirthDate,
                cancellationToken);
            logger.LogInformation(contactUpdated == null ? "Контакт не найден" : "Контакт обнавлен");

            await scope.Commit(cancellationToken);
            logger.LogInformation("Запрос UpdateContactAsync успешно обработан.");

            return contactUpdated;
        }
    }
}
