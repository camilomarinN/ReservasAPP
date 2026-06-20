using Microsoft.EntityFrameworkCore;
using ReservasApp.Models;

namespace ReservasApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Temporada> Temporadas { get; set; }

        public DbSet<Sede> Sedes { get; set; }

        public DbSet<Alojamiento> Alojamientos { get; set; }

        public DbSet<TipoTarifa> TiposTarifa { get; set; }

        public DbSet<Tarifa> Tarifas { get; set; }

        public DbSet<EstadoReserva> EstadosReserva { get; set; }

        public DbSet<Reserva> Reservas { get; set; }

        public DbSet<ReservaAlojamiento> ReservaAlojamientos { get; set; }

        public DbSet<Pago> Pagos { get; set; }

        public DbSet<Festivo> Festivos { get; set; }

        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        public DbSet<Rol> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tarifa>()
                .Property(t => t.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Tarifa>()
                .Property(t => t.PrecioPersonaAdicional)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Reserva>()
                .Property(r => r.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ReservaAlojamiento>()
                .Property(ra => ra.PrecioNoche)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ReservaAlojamiento>()
                .Property(ra => ra.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Pago>()
                .Property(p => p.Valor)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Documento)
                .IsUnique();

            modelBuilder.Entity<Festivo>()
                .HasIndex(f => f.Fecha)
                .IsUnique();

            modelBuilder.Entity<PasswordResetToken>()
                .HasIndex(t => t.TokenHash)
                .IsUnique();

            modelBuilder.Entity<ReservaAlojamiento>()
                .HasOne(ra => ra.Reserva)
                .WithMany(r => r.ReservaAlojamientos)
                .HasForeignKey(ra => ra.ReservaId);

            modelBuilder.Entity<ReservaAlojamiento>()
                .HasOne(ra => ra.Alojamiento)
                .WithMany(a => a.ReservaAlojamientos)
                .HasForeignKey(ra => ra.AlojamientoId);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Reserva)
                .WithMany(r => r.Pagos)
                .HasForeignKey(p => p.ReservaId);

            modelBuilder.Entity<PasswordResetToken>()
                .HasOne(t => t.Usuario)
                .WithMany(u => u.PasswordResetTokens)
                .HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId);
        }
    }
}