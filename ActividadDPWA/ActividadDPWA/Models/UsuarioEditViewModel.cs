using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class UsuarioEditViewModel
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Password { get; set; }

        [Required, StringLength(30)]
        public string Rol { get; set; } = "Cliente";

        [StringLength(120)]
        public string? Nombre { get; set; }

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }
    }
}
