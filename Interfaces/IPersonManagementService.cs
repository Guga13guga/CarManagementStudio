using CarManagementStudio.Models;

namespace CarManagementStudio.Interfaces;

public interface IPersonManagementService
{
    void AddPerson(Person person);
    List<Person> GetAllPersons();
    Person GetPersonById(int id);
    void DeletePerson(int id);
    void UpdatePerson(int id, Person updatedPerson);
}
