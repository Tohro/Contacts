using Contacts.Domain;
using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Domain.UseCases.GetContacts;
using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Models;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Tests
{
    public class UseCaseTests
    {
        [Fact]
        public async Task CreateContactUseCase_Should_Create_Contact()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CreateContactUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<ICreateContactStorage>();

            var expectedContact = new Contact
            {
                ID = Guid.NewGuid(),
                Name = "Тестовый контакт",
                MobilePhone = "+7-999-123-45-67",
                JobTitle = "Инженер",
                BirthDate = new DateTime(1990, 5, 15)
            };

            mockStorage.Setup(s => s.CreateContacAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedContact);

            mockScope.Setup(s => s.GetStorage<ICreateContactStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new CreateContactUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.CreateContactAsync(
                "Тестовый контакт",
                "+7-999-123-45-67",
                "Инженер",
                new DateTime(1990, 5, 15),
                CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedContact.ID, result.ID);
            Assert.Equal(expectedContact.Name, result.Name);
            mockStorage.Verify(s => s.CreateContacAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
            mockScope.Verify(s => s.Commit(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllContactsUseCase_Should_Return_All_Contacts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<GetAllContactsUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IGetAllContactsStorage>();

            var expectedContacts = new List<Contact>
            {
                new Contact
                {
                    ID = Guid.NewGuid(),
                    Name = "Контакт 1",
                    MobilePhone = "+7-999-111-11-11",
                    JobTitle = "Должность 1",
                    BirthDate = new DateTime(1990, 1, 1)
                },
                new Contact
                {
                    ID = Guid.NewGuid(),
                    Name = "Контакт 2",
                    MobilePhone = "+7-999-222-22-22",
                    JobTitle = "Должность 2",
                    BirthDate = new DateTime(1995, 2, 2)
                }
            };

            mockStorage.Setup(s => s.GetAllContactsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedContacts);

            mockScope.Setup(s => s.GetStorage<IGetAllContactsStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new GetAllContactsUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            var contactsList = result.ToList();
            Assert.Equal(2, contactsList.Count);
            mockStorage.Verify(s => s.GetAllContactsAsync(It.IsAny<CancellationToken>()), Times.Once);
            mockScope.Verify(s => s.Commit(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllContactsUseCase_Should_Return_Empty_When_No_Contacts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<GetAllContactsUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IGetAllContactsStorage>();

            mockStorage.Setup(s => s.GetAllContactsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Contact>());

            mockScope.Setup(s => s.GetStorage<IGetAllContactsStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new GetAllContactsUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.GetAllContactsAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateContactUseCase_Should_Update_Contact()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<UpdateContactUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IUpdateContactStorage>();

            var contactId = Guid.NewGuid();
            var expectedContact = new Contact
            {
                ID = contactId,
                Name = "Обновленный контакт",
                MobilePhone = "+7-999-999-99-99",
                JobTitle = "Обновленная должность",
                BirthDate = new DateTime(1995, 6, 15)
            };

            mockStorage.Setup(s => s.UpdateContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedContact);

            mockScope.Setup(s => s.GetStorage<IUpdateContactStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new UpdateContactUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.UpdateContactAsync(
                contactId,
                "Обновленный контакт",
                "+7-999-999-99-99",
                "Обновленная должность",
                new DateTime(1995, 6, 15),
                CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedContact.ID, result.ID);
            Assert.Equal("Обновленный контакт", result.Name);
            mockStorage.Verify(s => s.UpdateContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
            mockScope.Verify(s => s.Commit(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateContactUseCase_Should_Return_Null_When_Contact_Not_Found()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<UpdateContactUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IUpdateContactStorage>();

            mockStorage.Setup(s => s.UpdateContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync((Contact?)null);

            mockScope.Setup(s => s.GetStorage<IUpdateContactStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new UpdateContactUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.UpdateContactAsync(
                Guid.NewGuid(),
                "Имя",
                "Телефон",
                "Должность",
                DateTime.Now,
                CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteContactUseCase_Should_Delete_Contact()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<DeleteContactUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IDeleteContactStorage>();

            var contactId = Guid.NewGuid();
            var expectedContact = new Contact
            {
                ID = contactId,
                Name = "Удаляемый контакт",
                MobilePhone = "+7-999-888-88-88",
                JobTitle = "Удаляемая должность",
                BirthDate = new DateTime(1980, 12, 25)
            };

            mockStorage.Setup(s => s.DeleteContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedContact);

            mockScope.Setup(s => s.GetStorage<IDeleteContactStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new DeleteContactUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.DeleteContactAsync(contactId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(contactId, result.ID);
            mockStorage.Verify(s => s.DeleteContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()), Times.Once);
            mockScope.Verify(s => s.Commit(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteContactUseCase_Should_Return_Null_When_Contact_Not_Found()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<DeleteContactUseCase>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockScope = new Mock<IUnitOfWorkScope>();
            var mockStorage = new Mock<IDeleteContactStorage>();

            mockStorage.Setup(s => s.DeleteContactAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync((Contact?)null);

            mockScope.Setup(s => s.GetStorage<IDeleteContactStorage>())
                .Returns(mockStorage.Object);

            mockUnitOfWork.Setup(u => u.StartScope(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockScope.Object);

            var useCase = new DeleteContactUseCase(mockLogger.Object, mockUnitOfWork.Object);

            // Act
            var result = await useCase.DeleteContactAsync(Guid.NewGuid(), CancellationToken.None);

            // Assert
            Assert.Null(result);
        }
    }
}
