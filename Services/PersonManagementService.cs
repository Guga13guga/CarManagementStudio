using CarManagementStudio.Database;
using CarManagementStudio.Interfaces;
using CarManagementStudio.Models;

namespace CarManagementStudio.Services;

public class PersonManagementService: IPersonManagementService
{
    private readonly CarDbContext _context;

    public PersonManagementService()
    {
        _context = new CarDbContext();
    }

    public void AddPerson(Person person)
    {
        _context.Persons.Add(person);
        _context.SaveChanges();
    }

    public List<Person> GetAllPersons()
    {
        return _context.Persons.ToList();
    }

    public Person GetPersonById(int id)
    {
        return _context.Persons.FirstOrDefault(i=>i.Id==id);
    }

    public void DeletePerson(int id)
    {
        var person = _context.Persons.FirstOrDefault(i => i.Id == id);
        if (person != null)
        {
            _context.Persons.Remove(person);
            _context.SaveChanges();
        }
    }

   public void UpdatePerson(int id, Person updatedPerson)
    {
        var person = _context.Persons.FirstOrDefault(i => i.Id == id);
        if (person != null)
        {
            person.FirstName = updatedPerson.FirstName;
            person.Age = updatedPerson.Age;
            person.LastName = updatedPerson.LastName;
            person.Birthday = updatedPerson.Birthday;
            _context.SaveChanges();
        }
    }

}
