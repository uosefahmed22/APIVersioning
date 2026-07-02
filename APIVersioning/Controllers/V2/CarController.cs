using APIVersioning.Repositories;
using APIVersioning.V2;
using Microsoft.AspNetCore.Mvc;

namespace APIVersioning.Controllers.V2
{
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class CarController(ICarRepository carRepository) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllCars()
        {
            var cars = carRepository.GetAllCars();
            return Ok(CarResponse.FromCars(cars));
        }

        [HttpGet("{id}")]
        public IActionResult GetCarById(int id)
        {
            var car = carRepository.GetCarById(id);
            if (car == null)
                return NotFound();

            return Ok(CarResponse.FromCar(car));
        }
    }
}