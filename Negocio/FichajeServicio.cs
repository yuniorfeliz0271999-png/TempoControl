using System.Linq;
using TempoControl.Dominio;
using TempoControl.Datos.Repositorios;

namespace TempoControl.Negocio
{
    public class FichajeServicio
    {
        private readonly IRegistroFichajeRepositorio _repo;

        public FichajeServicio()
        {
            _repo = new RegistroFichajeRepositorio();
        }

        public void MarcarEntrada(int empleadoId)
        {
            var registro = new RegistroFichaje
            {
                EmpleadoId = empleadoId,
                HoraEntrada = DateTime.Now
            };

            _repo.RegistrarEntrada(registro);
        }

        public void MarcarSalida(int empleadoId)
        {
            _repo.RegistrarSalida(empleadoId);
        }

        // 🔥 REPORTE MENSUAL (YA INCLUIDO)
        public double CalcularHorasTrabajadas(int empleadoId, int mes, int anio)
        {
            var registros = _repo.ObtenerPorEmpleado(empleadoId);

            var filtrados = registros
                .Where(r => r.HoraEntrada.Month == mes 
                         && r.HoraEntrada.Year == anio 
                         && r.HoraSalida != null)
                .ToList();

            double totalHoras = 0;

            foreach (var r in filtrados)
            {
                totalHoras += (r.HoraSalida.Value - r.HoraEntrada).TotalHours;
            }

            return totalHoras;
        }
    }
}