using Microsoft.EntityFrameworkCore;
using TempoControl.Dominio;

namespace TempoControl.Datos.Contexto
{
    public class AppDbContext : DbContext
    {
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<RegistroFichaje> RegistrosFichaje { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=tempoControl.db");
        }
    }
}