using APIVersioning.Models;

namespace APIVersioning.V1
{
    public class CarResponse
    {
        public int Id { get; set; }
        public required string Make { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }

        private CarResponse() { }

        public static CarResponse FromCar(Car car)
        {
            ArgumentNullException.ThrowIfNull(car);

            var response =  new CarResponse
            {
                Id = car.Id,
                Make = car.Make,
                Model = car.Model,
                Year = car.Year
            };

            return response;
        }

        public static IEnumerable<CarResponse> FromCars(IEnumerable<Car> cars)
        {
            ArgumentNullException.ThrowIfNull(cars);
            return cars.Select(car => FromCar(car));
        }
    }
}
