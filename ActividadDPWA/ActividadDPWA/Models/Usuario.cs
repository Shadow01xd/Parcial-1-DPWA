using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Rol { get; set; } = "Cliente";

        [StringLength(120)]
        public string? Nombre { get; set; }

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Envio> Envios { get; set; } = new List<Envio>();

        public ICollection<Destinatario> Destinatarios { get; set; } = new List<Destinatario>();
    }
}