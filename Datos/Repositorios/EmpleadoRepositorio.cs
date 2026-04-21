using System.Linq;
using TempoControl.Dominio;
using TempoControl.Datos.Contexto;

namespace TempoControl.Datos.Repositorios
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
        private readonly AppDbContext _context;

        public EmpleadoRepositorio()
        {
            _context = new AppDbContext();
        }

        public void Crear(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            _context.SaveChanges();
        }

        public List<Empleado> ObtenerTodos()
        {
            return _context.Empleados.ToList();
        }

        public Empleado? ObtenerPorId(int id)
        {
            return _context.Empleados.FirstOrDefault(e => e.Id == id);
        }

        public void Actualizar(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            _context.SaveChanges();
        }

        public void Desactivar(int id)
        {
            var empleado = _context.Empleados.FirstOrDefault(e => e.Id == id);
            if (empleado != null)
            {
                empleado.Activo = false;
                _context.SaveChanges();
            }
        }
    }
}