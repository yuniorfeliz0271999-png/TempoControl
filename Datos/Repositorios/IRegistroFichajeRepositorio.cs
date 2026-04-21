using TempoControl.Dominio;

namespace TempoControl.Datos.Repositorios
{
    public interface IRegistroFichajeRepositorio
    {
        void RegistrarEntrada(RegistroFichaje registro);
        void RegistrarSalida(int empleadoId);
        List<RegistroFichaje> ObtenerPorEmpleado(int empleadoId);
    }
}