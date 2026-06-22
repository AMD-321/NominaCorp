using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominaCorp
namespace NominaCorp
{
    class Programador : Empleado
    {
        public string LenguajePrincipal { get; set; }

        public Programador(int idEmpleado, string lenguajePrincipal)
            : base(idEmpleado)
        {
            LenguajePrincipal = lenguajePrincipal;
        }

        public override string Trabajar()
        {
            return $"El programador {IdEmpleado} desarrolla software usando {LenguajePrincipal}.";
        }
    }
}