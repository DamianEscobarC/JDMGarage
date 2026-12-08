using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JDMGarage.Models
{
    [Table("Vehiculos")]
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }

        public int IdCliente { get; set; }

        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string Patente { get; set; } = string.Empty;
        public string Motor { get; set; } = string.Empty;
        public int Kilometraje { get; set; }
        public string? Color { get; set; }
        [NotMapped]
        public string NombreCompleto =>
    $"{Marca} {Modelo} - {Patente}";

        [ForeignKey(nameof(IdCliente))]
        public Cliente Cliente { get; set; } = null!;

        public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; }
            = new List<OrdenTrabajo>();
    }
}