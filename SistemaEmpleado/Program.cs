using SistemaEmpleado;

List<Empleado> empleados = new()
{
    new Empleado("Ana", 2000m),
    new Developer("Luis", 4000m),
    new TeamLeader("María", 6000m),
    new Manager("Carlos", 8000m)
};

Console.WriteLine("=== Sistema de empleados ===");

// Cada objeto ejecuta su propia versión de CalcularBono()
foreach (var e in empleados)
{
    Console.WriteLine($"{e.GetType().Name,-10} | {e.Nombre,-6} | Sueldo: {e.Sueldo:N2} | Bono: {e.CalcularBono():N2}");
}
