using CarManagementStudio.Database;
using CarManagementStudio.Interfaces;
using CarManagementStudio.Models;

namespace CarManagementStudio.Services;

public class CarManagementService : ICarManagementService
{
    private readonly CarDbContext _context;

    public CarManagementService()
    {
        _context = new CarDbContext();
    }

    public void AddCar(CarModel car)
    {
        _context.Cars.Add(car);
        _context.SaveChanges();
    }

    public void DeleteCar(int id)
    {
        var car = _context.Cars.FirstOrDefault(i=>i.Id==id);
        if (car != null)
        {
            _context.Cars.Remove(car);
            _context.SaveChanges();
        }
    }

    public List<CarModel> GetAllCars()
    {
        return _context.Cars.ToList();
    }

    public CarModel? GetCarById(int id)
    {
        return _context.Cars.FirstOrDefault(i => i.Id == id);
    }

    public List<CarModel> SortCarByModel(bool isAsceding)
    {
        return isAsceding
            ? _context.Cars.OrderBy(i => i.Model).ToList()
            : _context.Cars.OrderByDescending(i => i.Model).ToList();
    }

    public void UpdateCar(int carId, CarModel updatedCar)
    {
        var car = _context.Cars.FirstOrDefault(i => i.Id == carId);
        if (car != null)
        {
            car.Make = updatedCar.Make;
            car.Model = updatedCar.Model;
            car.Year = updatedCar.Year;
            car.Color = updatedCar.Color;
            car.PersonId = updatedCar.PersonId;
            _context.SaveChanges();
        }
    }
}
