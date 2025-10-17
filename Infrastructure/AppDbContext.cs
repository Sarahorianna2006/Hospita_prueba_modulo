using Microsoft.EntityFrameworkCore;
using Prueba14.Models;

namespace Prueba14.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Paciente> pacientes { get; set; }
    public DbSet<Medico> medicos { get; set; }
    public DbSet<Cita> citas { get; set; }
    public DbSet<HistorialCorreo> historialCorreos { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
}