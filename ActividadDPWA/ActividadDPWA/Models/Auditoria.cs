namespace ActividadDPWA.Models
{
    public class Auditoria
    {
        public int AuditoriaId { get; set; }

        public string Tabla { get; set; }

        public string Accion { get; set; }

        public int RegistroId { get; set; }

        public string ValoresAnteriores { get; set; }

        public string ValoresNuevos { get; set; }

        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; }

        public DateTime Fecha { get; set; }
    }
}