using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Excepciones
{
    internal class DocenteExcepcion : DominioExcepcion
    {
        public DocenteExcepcion(string mensaje) : base(mensaje) { }
    }
}
