using CarManagementStudio.Database;
using CarManagementStudio.Interfaces;
using CarManagementStudio.Models;

namespace CarManagementStudio.Services;

public class IdCardService : IIdCardService
{
    private readonly CarDbContext _context;
    public IdCardService()
    {
        _context = new CarDbContext();
    }
    public void AddNewCard(IdCard car)
    {
        _context.IdCards.Add(car);
        _context.SaveChanges();
    }

    public List<IdCard> GetAllCards()
    {
        return _context.IdCards.ToList();
    }

    public IdCard? GetCardById(int id)
    {
       return _context.IdCards.FirstOrDefault(i => i.Id == id);
    }

    public IdCard? GetCardByPersonalNumber(string personalNumber)
    {
        return _context.IdCards.FirstOrDefault(i => i.PersonalNumber == personalNumber);
    }

    public void RemoveNewCard(int id)
    {
        var card = _context.IdCards.FirstOrDefault(i => i.Id == id);
        if (card != null)
        {
            _context.IdCards.Remove(card);
            _context.SaveChanges();
        }
    }
}
