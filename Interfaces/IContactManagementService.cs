namespace CarManagementStudio.Interfaces;

public interface IContactManagementService
{
    void AddContact(Models.ContactInfo contact);
    void DeleteContact(int id);
    List<Models.ContactInfo> GetAllContacts();
    Models.ContactInfo? GetContactById(int id);
    List<Models.ContactInfo> SortContactsByName(bool isAscending);
    void UpdateContact(int contactId, Models.ContactInfo updatedContact);
}
