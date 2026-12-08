using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JDMGarage.Models
{
    [Table("OrdenesTrabajo")]
    public class OrdenTrabajo
    {
        [Key]
        public int IdOrden { get; set; }

        public int IdVehiculo { get; set; }
        public int IdServicio { get; set; }

        [Column(TypeName = "date")]
        public DateTime FechaIngreso { get; set; } = DateTime.Today;

        [Column(TypeName = "enum('Pendiente','En proceso','Completado','Cancelado')")]
        public string Estado { get; set; } = "Pendiente";

        public int CostoTotal { get; set; }
        public string? Observaciones { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        public Vehiculo Vehiculo { get; set; } = null!;

        [ForeignKey(nameof(IdServicio))]
        public Servicio Servicio { get; set; } = null!;
    }
}