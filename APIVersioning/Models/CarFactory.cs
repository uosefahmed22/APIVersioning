namespace APIVersioning.Models
{
    public class CarFactory
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Location { get; set; }
        public int CarsProduced { get; set; }
    }
}


