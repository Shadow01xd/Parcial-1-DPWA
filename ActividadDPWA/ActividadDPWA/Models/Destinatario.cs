using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class Destinatario
    {
        [Key]
        public int DestinatarioId { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(80)]
        public string Ciudad { get; set; } = string.Empty;

        [Required]
        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; }

        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    }
}