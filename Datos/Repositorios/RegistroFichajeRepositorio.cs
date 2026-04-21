using TempoControl.Dominio;
using TempoControl.Datos.Contexto;

namespace TempoControl.Datos.Repositorios
{
    public class RegistroFichajeRepositorio : IRegistroFichajeRepositorio
    {
        private readonly AppDbContext _context;

        public RegistroFichajeRepositorio()
        {
            _context = new AppDbContext();
        }

        public void RegistrarEntrada(RegistroFichaje registro)
        {
            _context.RegistrosFichaje.Add(registro);
            _context.SaveChanges();
        }

        public void RegistrarSalida(int empleadoId)
        {
            var registro = _context.RegistrosFichaje
                .Where(r => r.EmpleadoId == empleadoId && r.HoraSalida == null)
                .FirstOrDefault();

            if (registro != null)
            {
                registro.HoraSalida = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<RegistroFichaje> ObtenerPorEmpleado(int empleadoId)
        {
            return _context.RegistrosFichaje
                .Where(r => r.EmpleadoId == empleadoId)
                .ToList();
        }
    }
}