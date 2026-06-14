using SQLite;

namespace CarFleetApp.Models
{
    [Table("Cars")]
    public class Car
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string? Brand { get; set; }

        [NotNull]
        public string? Model { get; set; }

        public int Year { get; set; }

        [Indexed]
        public string? LicensePlate { get; set; }

        public double Mileage { get; set; }
    }
}