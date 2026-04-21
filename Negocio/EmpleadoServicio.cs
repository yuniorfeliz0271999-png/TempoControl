using TempoControl.Dominio;
using TempoControl.Datos.Repositorios;

namespace TempoControl.Negocio
{
    public class EmpleadoServicio
    {
        private readonly IEmpleadoRepositorio _repositorio;

        public EmpleadoServicio()
        {
            _repositorio = new EmpleadoRepositorio();
        }

        public void CrearEmpleado(string nombre, string departamento, string posicion)
        {
            var empleado = new Empleado
            {
                NombreCompleto = nombre,
                Departamento = departamento,
                Posicion = posicion
            };

            _repositorio.Crear(empleado);
        }

        public List<Empleado> ObtenerEmpleados()
        {
            return _repositorio.ObtenerTodos();
        }

        public void DesactivarEmpleado(int id)
        {
            _repositorio.Desactivar(id);
        }
    }
}