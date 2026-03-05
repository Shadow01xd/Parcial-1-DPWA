using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class Sucursal
    {
        [Key]
        public int SucursalId { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Departamento { get; set; } = string.Empty;

        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    }
}