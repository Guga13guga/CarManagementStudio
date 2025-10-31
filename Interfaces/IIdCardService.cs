using CarManagementStudio.Models;

namespace CarManagementStudio.Interfaces;

public interface IIdCardService
{
    void AddNewCard(IdCard car);
    void RemoveNewCard(int id);
    IdCard? GetCardById(int id);
    IdCard? GetCardByPersonalNumber(string personalNumber);
    List<IdCard> GetAllCards();
}
