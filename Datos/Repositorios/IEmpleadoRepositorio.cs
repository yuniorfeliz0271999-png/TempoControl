using TempoControl.Dominio;

namespace TempoControl.Datos.Repositorios
{
    public interface IEmpleadoRepositorio
    {
        void Crear(Empleado empleado);
        List<Empleado> ObtenerTodos();
        Empleado ObtenerPorId(int id);
        void Actualizar(Empleado empleado);
        void Desactivar(int id);
    }
}