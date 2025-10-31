namespace CarManagementStudio.Interfaces;

public interface ICarManagementService
{
    void AddCar(Models.CarModel car);
    void DeleteCar(int id);
    List<Models.CarModel> GetAllCars();
    Models.CarModel? GetCarById(int id);
    List<Models.CarModel> SortCarByModel(bool isAsceding);
    void UpdateCar(int carId, Models.CarModel updatedCar);
}
