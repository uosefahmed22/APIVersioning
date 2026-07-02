namespace APIVersioning.Models
{
    public class Car
    {
        public int Id { get; set; }

        public required string Make { get; set; }

        public required string Model { get; set; }

        public int Year { get; set; }

        public decimal Price { get; set; }

        public bool IsElectric { get; set; }
    }
}
