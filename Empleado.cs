using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominaCorp
{
    class Empleado
    {
        private int idEmpleado;

        public int IdEmpleado
        {
            get { return idEmpleado; }
            set
            {
                if (value > 0)
                {
                    idEmpleado = value;
                }
            }
        }

        public Empleado(int idEmpleado)
        {
            IdEmpleado = idEmpleado;
        }

        public virtual string Trabajar()
        {
            return $"El empleado {IdEmpleado} está trabajando.";
        }
    }
}