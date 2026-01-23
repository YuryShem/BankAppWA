using BankAppWA.Core.PersonModels;
using BankAppWA.Services.AccountServices;
using BankAppWA.Services.PersonServices;
using Microsoft.AspNetCore.Mvc;

namespace BankAppWA.Controllers
{
    [ApiController]
    [Route("api/persons")]
    public class PersonsController : Controller
    {
        [HttpGet("{id}")]
        public PersonViewModel GetPersonView(int id)
        {
            return PersonService.GetPersonView(id);
        }

        [HttpGet]
        public List<PersonViewModel> GetPersons()
        {
            return PersonService.GetPersonsList(PersonService.GetDbPersonsList());
        }

        [HttpPost]
        public PersonViewModel CreatePerson([FromBody] PersonViewModel newPerson)
        {
            return PersonService.GetPersonView(PersonService.CreatePerson(newPerson));
        }

        [HttpPut("{id}")]
        public PersonViewModel ReplacePerson(int id, [FromBody] PersonViewModel person)
        {
            PersonService.UpdatePerson(id, person);

            return PersonService.GetPersonView(id);
        }

        [HttpDelete("{id}")]
        public void DeletePerson(int id)
        {
            PersonService.RemovePerson(id);    
        }
    }
}
