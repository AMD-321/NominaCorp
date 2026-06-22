using NominaCorp;
using NominaCorp.NominaCorp;
class Program
{
    static void Main(string[] args)
    {
        List<Empleado> empleados = new List<Empleado>();

        empleados.Add(new Programador(1, "C#"));
        empleados.Add(new Disenador(2, "Photoshop"));
        empleados.Add(new Programador(3, "Java"));
        empleados.Add(new Disenador(4, "Illustrator"));

        foreach (Empleado empleado in empleados)
        {
            Console.WriteLine(empleado.Trabajar());
        }
    }
}