using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Domain.UseCases.GetContacts;
using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Models;
using Contacts.Storage;
using Contacts.Storages;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests
{
    public class StorageTests
    {
        private DbContextContacts CreateInMemoryContext(string databaseName)
        {
            var options = new DbContextOptionsBuilder<DbContextContacts>()
                .UseInMemoryDatabase(databaseName: databaseName)
                .Options;
            return new DbContextContacts(options);
        }

        [Fact]
        public async Task CreateContactStorage_Should_Create_Contact()
        {
            // Arrange
            using var context = CreateInMemoryContext("CreateContactTest");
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
            
            var savedContact = await context.Contacts.FindAsync(result.ID);
            Assert.NotNull(savedContact);
        }

        [Fact]
        public async Task GetAllContactsStorage_Should_Return_All_Contacts()
        {
            // Arrange
            using var context = CreateInMemoryContext("GetAllContactsTest");
            var testContact = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Тестовый контакт",
                MobilePhone = "+7-999-000-00-00",
                JobTitle = "Тестировщик",
                BirthDate = new DateTime(1985, 3, 20)
            };
            context.Contacts.Add(testContact);
            await context.SaveChangesAsync();

            var storage = new GetAllContactsStorage(context);

            // Act
            var result = await storage.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            var contactsList = result.ToList();
            Assert.Single(contactsList);
            Assert.Equal(testContact.ID, contactsList[0].ID);
            Assert.Equal(testContact.Name, contactsList[0].Name);
        }

        [Fact]
        public async Task GetAllContactsStorage_Should_Return_Empty_When_No_Contacts()
        {
            // Arrange
            using var context = CreateInMemoryContext("GetAllContactsEmptyTest");
            var storage = new GetAllContactsStorage(context);

            // Act
            var result = await storage.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateContactStorage_Should_Update_Contact()
        {
            // Arrange
            using var context = CreateInMemoryContext("UpdateContactTest");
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

            var updatedContact = await context.Contacts.FindAsync(existingContact.ID);
            Assert.NotNull(updatedContact);
            Assert.Equal(newName, updatedContact.Name);
        }

        [Fact]
        public async Task UpdateContactStorage_Should_Return_Null_When_Contact_Not_Found()
        {
            // Arrange
            using var context = CreateInMemoryContext("UpdateContactNotFoundTest");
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
        public async Task DeleteContactStorage_Should_Delete_Contact()
        {
            // Arrange
            using var context = CreateInMemoryContext("DeleteContactTest");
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
            
            var deletedContact = await context.Contacts.FindAsync(contactToDelete.ID);
            Assert.Null(deletedContact);
        }
    }
}
