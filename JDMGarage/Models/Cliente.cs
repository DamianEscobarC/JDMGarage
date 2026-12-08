using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JDMGarage.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";

        public ICollection<Vehiculo> Vehiculos { get; set; }
            = new List<Vehiculo>();
    }
}