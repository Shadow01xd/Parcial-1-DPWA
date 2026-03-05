using System.ComponentModel.DataAnnotations;

namespace ActividadDPWA.Models
{
    public class Cobro
    {
        [Key]
        public int CobroId { get; set; }

        [Required]
        public int EnvioId { get; set; }
        public Envio Envio { get; set; }

        [Required]
        public decimal Monto { get; set; }

        public decimal Comision { get; set; }

        public DateTime FechaCobro { get; set; } = DateTime.Now;

        [Required, StringLength(50)]
        public string MetodoCobro { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Estado { get; set; } = "Pagado";

        [StringLength(100)]
        public string? Referencia { get; set; }

    }
}