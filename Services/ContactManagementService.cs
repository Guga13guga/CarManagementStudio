using CarManagementStudio.Database;
using CarManagementStudio.Interfaces;
using CarManagementStudio.Models;

namespace CarManagementStudio.Services;

public class ContactManagementService : IContactManagementService
{
    private readonly CarDbContext _context;

    public ContactManagementService()
    {
        _context = new CarDbContext();
    }
    public void AddContact(ContactInfo contact)
    {
       _context.ContactInfos.Add(contact);
        _context.SaveChanges();
    }

    public void DeleteContact(int id)
    {
        var contact = _context.ContactInfos.FirstOrDefault(i => i.Id == id);
        if (contact != null)
        {
            _context.ContactInfos.Remove(contact);
            _context.SaveChanges();
        }
    }

    public List<ContactInfo> GetAllContacts()
    {
        return _context.ContactInfos.ToList();
    }

    public ContactInfo? GetContactById(int id)
    {
        return _context.ContactInfos.FirstOrDefault(i => i.Id == id);
    }

    public List<ContactInfo> SortContactsByName(bool isAscending)
    {
        return isAscending
            ? _context.ContactInfos.OrderBy(i => i.Email).ToList()
            : _context.ContactInfos.OrderByDescending(i => i.Email).ToList();
    }

    public void UpdateContact(int contactId, ContactInfo updatedContact)
    {
        var contact = _context.ContactInfos.FirstOrDefault(i => i.Id == contactId);
        if (contact != null)
        {
            contact.Email = updatedContact.Email;
            contact.PhoneNumber = updatedContact.PhoneNumber;
            contact.Address = updatedContact.Address;
            _context.SaveChanges();
        }
    }
}
