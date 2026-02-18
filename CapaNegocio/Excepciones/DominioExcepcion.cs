using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Excepciones
{
    internal class DominioExcepcion : Exception
    {
        public DominioExcepcion(string mensaje) : base(mensaje) { }
    }
}
