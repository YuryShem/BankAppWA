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
        public Person GetPerson(int id)
        {
            return PersonService.GetPerson(id);
        }

        [HttpGet]
        public List<Person> GetPersons()
        {
            return PersonService.GetPersonsList(PersonService.GetDbPersonsList());
        }

        [HttpPost]
        public Person CreatePerson([FromBody] PersonViewModel newPerson)
        {
            return PersonService.GetPerson(PersonService.CreatePerson(newPerson));
        }

        [HttpPut("{id}")]
        public Person ReplacePerson(int id, [FromBody] PersonViewModel person)
        {
            return PersonService.GetPerson(PersonService.UpdatePerson(id, person));
        }

        [HttpDelete("{id}")]
        public void DeletePerson(int id)
        {
            PersonService.RemovePerson(id);    
        }
    }
}
