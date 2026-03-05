using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ActividadDPWA.Models
{
    public class Paquete
    {
        [Key]
        public int PaqueteId { get; set; }

        [Required]
        public int EnvioId { get; set; }

        [ForeignKey(nameof(EnvioId))]
        public Envio Envio { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Peso { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Alto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Ancho { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Largo { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; } = string.Empty;
    }
}