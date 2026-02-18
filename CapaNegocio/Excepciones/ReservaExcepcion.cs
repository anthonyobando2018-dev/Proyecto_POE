using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Excepciones
{
    internal class ReservaExcepcion : DominioExcepcion
    {
        public ReservaExcepcion(string mensaje) : base(mensaje) { }
    }
}
