using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JDMGarage.Models
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        public int IdServicio { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int PrecioBase { get; set; }

        public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; }
            = new List<OrdenTrabajo>();
    }
}