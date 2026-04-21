using TempoControl.Negocio;

var servicio = new EmpleadoServicio();
var fichajeServicio = new FichajeServicio();

while (true)
{
    Console.WriteLine("\n--- TEMPOCONTROL ---");
    Console.WriteLine("1. Crear empleado");
    Console.WriteLine("2. Ver empleados");
    Console.WriteLine("3. Desactivar empleado");
    Console.WriteLine("4. Marcar entrada");
    Console.WriteLine("5. Marcar salida");
    Console.WriteLine("6. Reporte mensual");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine();

            Console.Write("Departamento: ");
            var departamento = Console.ReadLine();

            Console.Write("Posición: ");
            var posicion = Console.ReadLine();

            servicio.CrearEmpleado(nombre, departamento, posicion);
            Console.WriteLine("Empleado creado!");
            break;

        case "2":
            var empleados = servicio.ObtenerEmpleados();
            foreach (var e in empleados)
            {
                Console.WriteLine($"ID: {e.Id} | Nombre: {e.NombreCompleto} | Activo: {e.Activo}");
            }
            break;

        case "3":
            Console.Write("ID del empleado a desactivar: ");
            int id = int.Parse(Console.ReadLine());
            servicio.DesactivarEmpleado(id);
            Console.WriteLine("Empleado desactivado!");
            break;

        case "4":
            Console.Write("ID del empleado: ");
            int idEntrada = int.Parse(Console.ReadLine());
            fichajeServicio.MarcarEntrada(idEntrada);
            Console.WriteLine("Entrada registrada!");
            break;

        case "5":
            Console.Write("ID del empleado: ");
            int idSalida = int.Parse(Console.ReadLine());
            fichajeServicio.MarcarSalida(idSalida);
            Console.WriteLine("Salida registrada!");
            break;

        case "6":
            Console.Write("ID del empleado: ");
            int idRep = int.Parse(Console.ReadLine());

            Console.Write("Mes (1-12): ");
            int mes = int.Parse(Console.ReadLine());

            Console.Write("Año: ");
            int anio = int.Parse(Console.ReadLine());

            var horas = fichajeServicio.CalcularHorasTrabajadas(idRep, mes, anio);

            Console.WriteLine($"Total de horas trabajadas: {horas}");
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Opción inválida");
            break;
    }
}