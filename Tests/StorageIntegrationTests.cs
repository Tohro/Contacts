using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Domain.UseCases.GetContacts;
using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Models;
using Contacts.Storage;
using Contacts.Storages;
using Xunit;

namespace Tests
{
    public class StorageIntegrationTests : IClassFixture<StorageTestFixture>
    {
        private readonly StorageTestFixture _fixture;

        public StorageIntegrationTests(StorageTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task CreateContactStorage_Should_Create_Contact_In_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            var storage = new CreateContactStorage(context);
            var name = "Иван Петров";
            var phone = "+7-999-123-45-67";
            var jobTitle = "Инженер";
            var birthDate = new DateTime(1990, 5, 15);

            // Act
            var result = await storage.CreateContacAsync(name, phone, jobTitle, birthDate, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.ID);
            Assert.Equal(name, result.Name);
            Assert.Equal(phone, result.MobilePhone);
            Assert.Equal(jobTitle, result.JobTitle);
            Assert.Equal(birthDate, result.BirthDate);

            // Verify in database
            var savedContact = await context.Contacts.FindAsync(result.ID);
            Assert.NotNull(savedContact);
            Assert.Equal(name, savedContact.Name);
        }

        [Fact]
        public async Task GetAllContactsStorage_Should_Return_All_Contacts_From_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            
            // Clean database
            context.Contacts.RemoveRange(context.Contacts);
            await context.SaveChangesAsync();

            var testContact1 = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Контакт 1",
                MobilePhone = "+7-999-111-11-11",
                JobTitle = "Должность 1",
                BirthDate = new DateTime(1990, 1, 1)
            };
            var testContact2 = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Контакт 2",
                MobilePhone = "+7-999-222-22-22",
                JobTitle = "Должность 2",
                BirthDate = new DateTime(1995, 2, 2)
            };
            
            context.Contacts.AddRange(testContact1, testContact2);
            await context.SaveChangesAsync();

            var storage = new GetAllContactsStorage(context);

            // Act
            var result = await storage.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            var contactsList = result.ToList();
            Assert.Equal(2, contactsList.Count);
            Assert.Contains(contactsList, c => c.Name == "Контакт 1");
            Assert.Contains(contactsList, c => c.Name == "Контакт 2");
        }

        [Fact]
        public async Task GetAllContactsStorage_Should_Return_Empty_When_No_Contacts_In_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            
            // Clean database
            context.Contacts.RemoveRange(context.Contacts);
            await context.SaveChangesAsync();

            var storage = new GetAllContactsStorage(context);

            // Act
            var result = await storage.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateContactStorage_Should_Update_Contact_In_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            
            var existingContact = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Старое имя",
                MobilePhone = "+7-999-111-11-11",
                JobTitle = "Старая должность",
                BirthDate = new DateTime(1990, 1, 1)
            };
            context.Contacts.Add(existingContact);
            await context.SaveChangesAsync();

            var storage = new UpdateContactStorage(context);
            var newName = "Новое имя";
            var newPhone = "+7-999-222-22-22";
            var newJobTitle = "Новая должность";
            var newBirthDate = new DateTime(1995, 6, 15);

            // Act
            var result = await storage.UpdateContactAsync(
                existingContact.ID,
                newName,
                newPhone,
                newJobTitle,
                newBirthDate,
                CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(newName, result.Name);
            Assert.Equal(newPhone, result.MobilePhone);
            Assert.Equal(newJobTitle, result.JobTitle);
            Assert.Equal(newBirthDate, result.BirthDate);

            // Verify in database
            var updatedContact = await context.Contacts.FindAsync(existingContact.ID);
            Assert.NotNull(updatedContact);
            Assert.Equal(newName, updatedContact.Name);
            Assert.Equal(newPhone, updatedContact.MobilePhone);
        }

        [Fact]
        public async Task UpdateContactStorage_Should_Return_Null_When_Contact_Not_Found_In_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            var storage = new UpdateContactStorage(context);
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await storage.UpdateContactAsync(
                nonExistentId,
                "Имя",
                "Телефон",
                "Должность",
                DateTime.Now,
                CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteContactStorage_Should_Delete_Contact_From_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            
            var contactToDelete = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Удаляемый контакт",
                MobilePhone = "+7-999-333-33-33",
                JobTitle = "Удаляемая должность",
                BirthDate = new DateTime(1980, 12, 25)
            };
            context.Contacts.Add(contactToDelete);
            await context.SaveChangesAsync();

            var storage = new DeleteContactStorage(context);

            // Act
            var result = await storage.DeleteContactAsync(contactToDelete.ID, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(contactToDelete.ID, result.ID);

            // Verify deleted from database
            var deletedContact = await context.Contacts.FindAsync(contactToDelete.ID);
            Assert.Null(deletedContact);
        }

        [Fact]
        public async Task Full_Contact_Lifecycle_In_Real_Database()
        {
            // Arrange
            using var context = _fixture.GetDbContext;
            
            // Clean database
            context.Contacts.RemoveRange(context.Contacts);
            await context.SaveChangesAsync();

            var createStorage = new CreateContactStorage(context);
            var getAllStorage = new GetAllContactsStorage(context);
            var updateStorage = new UpdateContactStorage(context);
            var deleteStorage = new DeleteContactStorage(context);

            // Act - Create
            var createdContact = await createStorage.CreateContacAsync(
                "Созданный контакт",
                "+7-999-000-00-00",
                "Начальная должность",
                new DateTime(2000, 1, 1),
                CancellationToken.None);

            // Assert - Create
            Assert.NotNull(createdContact);
            var allContacts = await getAllStorage.GetAllContactsAsync(CancellationToken.None);
            Assert.Single(allContacts);

            // Act - Update
            var updatedContact = await updateStorage.UpdateContactAsync(
                createdContact.ID,
                "Обновленный контакт",
                "+7-999-999-99-99",
                "Новая должность",
                new DateTime(2005, 5, 5),
                CancellationToken.None);

            // Assert - Update
            Assert.NotNull(updatedContact);
            Assert.Equal("Обновленный контакт", updatedContact.Name);

            // Act - Delete
            var deletedContact = await deleteStorage.DeleteContactAsync(
                createdContact.ID,
                CancellationToken.None);

            // Assert - Delete
            Assert.NotNull(deletedContact);
            allContacts = await getAllStorage.GetAllContactsAsync(CancellationToken.None);
            Assert.Empty(allContacts);
        }
    }
}
