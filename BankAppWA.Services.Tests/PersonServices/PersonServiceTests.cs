using BankAppWA.Core.PersonModels;
using BankAppWA.Services.AccountServices;
using BankAppWA.Services.Exceptions;
using BankAppWA.Services.PersonServices;
using System.Text.Json;

namespace BankAppWA.Services.Tests.PersonServices
{
    public class PersonServiceTests
    {
        [Fact]
        public void GetPerson_ReturnsPersonWithIdEqualOne()
        {
            int id = 1;
            Person person = new Person()
            {
                Id = 1, 
                Name = "Petr",
                Surname = "Petrov"
            };
            string expectedJson = JsonSerializer.Serialize(person);
            
            string actualJson = JsonSerializer.Serialize(PersonService.GetPerson(id));

            Assert.Equal(expectedJson, actualJson);
        }

        [Fact]
        public void GetPersonView_ReturnsPersonWithIdEqualOne()
        {
            int id = 1;
            PersonViewModel person = new()
            {
                Name = "Petr",
                Surname = "Petrov"
            };
            string expectedJson = JsonSerializer.Serialize(person);

            string actualJson = JsonSerializer.Serialize(PersonService.GetPersonView(id));

            Assert.Equal(expectedJson, actualJson);
        }

        [Fact]
        public void UpdatePerson_ChangePersonNameAndSurnameWithIdEqualOne()
        {
            int id = 1;
            PersonViewModel person = new()
            {
                Name = "Petr",
                Surname = "Petrov"
            };
            string expectedJson = JsonSerializer.Serialize(person);

            PersonService.UpdatePerson(id, person);
            string actualJson = JsonSerializer.Serialize(PersonService.GetPersonView(id));

            Assert.Equal(expectedJson, actualJson);
        }

        [Fact]
        public void GetPerson_ThrowsPersonExceptionWhenIdIs100()
        {
            int id = 100;
            var expectedMessage = "There is no person with this ID.";

            var ex = Assert.Throws<PersonException>(() => PersonService.GetPerson(id));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void GetPersonView_ThrowsPersonExceptionWhenIdIs100()
        {
            int id = 100;
            var expectedMessage = "There is no person with this ID.";

            var ex = Assert.Throws<PersonException>(() => PersonService.GetPersonView(id));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void UpdatePerson_ThrowsPersonExceptionWhenIdIs100()
        {
            int id = 100;
            PersonViewModel person = new() { Name = "Ivan", Surname = "Ivanov" };
            var expectedMessage = "There is no person with this ID.";

            var ex = Assert.Throws<PersonException>(() => PersonService.UpdatePerson(id, person));

            Assert.Equal(expectedMessage, ex.Message);
        }

        [Fact]
        public void RemovePerson_ThrowsPersonExceptionWhenIdIs100()
        {
            int id = 100;
            var expectedMessage = "There is no person with this ID.";

            var ex = Assert.Throws<PersonException>(() => PersonService.RemovePerson(id));

            Assert.Equal(expectedMessage, ex.Message);
        }
    }
}
