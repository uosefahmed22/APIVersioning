using APIVersioning.Models;

namespace APIVersioning.Repositories
{
    public interface ICarRepository
    {
        IEnumerable<Car> GetAllCars();
        Car? GetCarById(int id);
    }
}
