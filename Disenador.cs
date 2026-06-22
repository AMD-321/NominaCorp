using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominaCorp
{
    class Disenador : Empleado
    {
        public string HerramientaFavorita { get; set; }

        public Disenador(int idEmpleado, string herramientaFavorita)
            : base(idEmpleado)
        {
            HerramientaFavorita = herramientaFavorita;
        }

        public override string Trabajar()
        {
            return $"El diseñador {IdEmpleado} crea diseños usando {HerramientaFavorita}.";
        }
    }
}