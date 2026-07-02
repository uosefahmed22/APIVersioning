using APIVersioning.Models;

namespace APIVersioning.V2
{
    public class CarResponse
    {
        public int Id { get; set; }

        public required string Brand { get; set; }

        public required string Model { get; set; }

        public int Year { get; set; }

        public decimal Price { get; set; }

        public bool IsElectric { get; set; }

        public required string FullName { get; set; }

        public int Age { get; set; }

        private CarResponse() { }

        public static CarResponse FromCar(Car car)
        {
            ArgumentNullException.ThrowIfNull(car);

            return new CarResponse
            {
                Id = car.Id,
                Brand = car.Make,
                Model = car.Model,
                Year = car.Year,
                Price = car.Price,
                IsElectric = car.IsElectric,
                FullName = $"{car.Make} {car.Model}",
                Age = DateTime.UtcNow.Year - car.Year
            };
        }

        public static IEnumerable<CarResponse> FromCars(IEnumerable<Car> cars)
        {
            ArgumentNullException.ThrowIfNull(cars);

            return cars.Select(FromCar);
        }
    }
}