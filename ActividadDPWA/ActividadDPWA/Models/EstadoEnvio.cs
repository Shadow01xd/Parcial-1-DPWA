using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class EstadoEnvio
    {
        [Key]
        public int EstadoId { get; set; }

        [Required, StringLength(60)]
        public string NombreEstado { get; set; } = string.Empty;

        [StringLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        // 1 Estado -> muchos Envios
        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    }
}