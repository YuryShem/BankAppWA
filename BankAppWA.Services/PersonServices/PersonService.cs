using BankAppWA.Core.PersonModels;
using BankAppWA.Infrastructure;
using BankAppWA.Services.Exceptions;

namespace BankAppWA.Services.PersonServices
{
    public class PersonService
    {
        public static Person GetPerson(int personId)
        {
            Person person = new Person();

            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbPerson = context.Persons.Find(personId);

                    person.Id = dbPerson.PersonId;
                    person.Name = dbPerson.Name.Trim();
                    person.Surname = dbPerson.Surname.Trim();
                }

                return person;
            }
            catch (PersonException)
            {
                throw;
            }
        }

        public static PersonViewModel GetPersonView(int personId)
        {
            PersonViewModel person = new PersonViewModel();

            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbPerson = context.Persons.Find(personId);

                    person.Name = dbPerson.Name.Trim();
                    person.Surname = dbPerson.Surname.Trim();
                }

                return person;
            }
            catch (PersonException)
            {
                throw;
            }
        }

        public static List<PersonsTable> GetDbPersonsList()
        {
            using (var context = new BankDbConnection())
            {
                var persons = context.Persons.ToList();
                return persons;
            }
        }

        public static List<Person> GetPersonsList(List<PersonsTable> dbPersons)
        {
            List<Person> persons = [];
            //Person person = new Person();
            
            foreach (var dbPerson in dbPersons)
            {
                Person person = new Person();

                person.Id = dbPerson.PersonId;
                person.Name= dbPerson.Name.Trim();
                person.Surname= dbPerson.Surname.Trim();
                persons.Add(person);
            }

            return persons;
        }

        public static int CreatePerson(PersonViewModel person)
        {
            using (var context = new BankDbConnection())
            {
                var dbPerson = new PersonsTable
                {
                    Name = person.Name,
                    Surname = person.Surname
                };

                context.Persons.Add(dbPerson);
                context.SaveChanges();

                return dbPerson.PersonId;
            }
        }

        public static int UpdatePerson(int personId, PersonViewModel person)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var dbPerson = context.Persons.Find(personId);

                    dbPerson.Name = person.Name;
                    dbPerson.Surname = person.Surname;

                    context.SaveChanges();

                    return dbPerson.PersonId;
                }
            }
            catch (PersonException)
            {
                throw;
            }
        }

        public static void RemovePerson(int personId)
        {
            try
            {
                using (var context = new BankDbConnection())
                {
                    var person = context.Persons.Find(personId);

                    context.Persons.Remove(person);
                    context.SaveChanges();
                }
            }
            catch (PersonException)
            {
                throw;
            }
        }

        //public static void RegisterPerson(string name, string surname, string login, string password)
        //{
        //    using (var context = new BankDbConnection())
        //    {
        //        var person = new PersonsTable
        //        {
        //            Name = name,
        //            Surname = surname
        //        };

        //        context.Persons.Add(person);
        //        context.SaveChanges();

        //        var logAndPassw = new LoginTable
        //        {
        //            Login = login,
        //            Password = password,
        //            PersonId = person.PersonId
        //        };

        //        context.Login.Add(logAndPassw);
        //        context.SaveChanges();
        //    }
        //}
    }
}
