using ActividadDPWA.Models;
using Microsoft.EntityFrameworkCore;

namespace ActividadDPWA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }          
        public DbSet<Destinatario> Destinatarios { get; set; }
        public DbSet<EstadoEnvio> EstadosEnvio { get; set; }
        public DbSet<Envio> Envios { get; set; }
        public DbSet<Paquete> Paquetes { get; set; }

        public DbSet<Sucursal> Sucursales { get; set; }        
        public DbSet<Cobro> Cobros { get; set; }               
        public DbSet<Auditoria> Auditorias { get; set; }       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Usuario)
                .WithMany(u => u.Envios)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Destinatario>()
                .HasOne(d => d.Usuario)
                .WithMany(u => u.Destinatarios)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Destinatario)
                .WithMany(d => d.Envios)
                .HasForeignKey(e => e.DestinatarioId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Envio>()
                .HasOne(e => e.EstadoEnvio)
                .WithMany(es => es.Envios)
                .HasForeignKey(e => e.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paquete>()
                .HasOne(p => p.Envio)
                .WithMany(e => e.Paquetes)
                .HasForeignKey(p => p.EnvioId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Sucursal)
                .WithMany(s => s.Envios)
                .HasForeignKey(e => e.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Cobro>()
                .HasOne(c => c.Envio)
                .WithOne(e => e.Cobro)
                .HasForeignKey<Cobro>(c => c.EnvioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Envio>()
                .Property(e => e.Costo)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Paquete>()
                .Property(p => p.Peso)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Cobro>()
                .Property(c => c.Monto)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Cobro>()
                .Property(c => c.Comision)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Envio>()
                .HasIndex(e => e.NumeroGuia)
                .IsUnique();
        }
    }
}
