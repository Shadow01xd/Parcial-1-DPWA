using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ActividadDPWA.Models
{
    public class Envio
    {
        [Key]
        public int EnvioId { get; set; }

        [Required, StringLength(30)]
        public string NumeroGuia { get; set; } = string.Empty;

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario Usuario { get; set; } = null!;

        [Required]
        public int DestinatarioId { get; set; }

        [ForeignKey(nameof(DestinatarioId))]
        public Destinatario Destinatario { get; set; } = null!;

        [Required]
        public int EstadoId { get; set; }

        [ForeignKey(nameof(EstadoId))]
        public EstadoEnvio EstadoEnvio { get; set; } = null!;

        [Required]
        public int SucursalId { get; set; }

        [ForeignKey(nameof(SucursalId))]
        public Sucursal Sucursal { get; set; } = null!;

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaEnvio { get; set; }

        public DateTime? FechaRecoleccion { get; set; }

        public DateTime? FechaEntrega { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Costo { get; set; }

        public ICollection<Paquete> Paquetes { get; set; } = new List<Paquete>();

        public Cobro? Cobro { get; set; }
    }
}