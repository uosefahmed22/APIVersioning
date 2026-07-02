using APIVersioning.Models;
using APIVersioning.Repositories;

namespace APIVersioning.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly List<Car> _cars;

        public CarRepository()
        {
            _cars = new List<Car>
            {
                new Car { Id = 1, Make = "Tesla",     Model = "Model S",  Year = 2020, Price = 79999.99m, IsElectric = true  },
                new Car { Id = 2, Make = "Ford",      Model = "Mustang",  Year = 2019, Price = 55999.99m, IsElectric = false },
                new Car { Id = 3, Make = "Chevrolet", Model = "Bolt EV",  Year = 2021, Price = 36999.99m, IsElectric = true  }
            };
        }

        public IEnumerable<Car> GetAllCars()
        {
            return _cars;
        }

        public Car? GetCarById(int id)
        {
            return _cars.FirstOrDefault(c => c.Id == id);
        }
    }
}
