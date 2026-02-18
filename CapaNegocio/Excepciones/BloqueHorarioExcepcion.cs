using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Excepciones
{
    internal class BloqueHorarioExcepcion : DominioExcepcion
    {
        public BloqueHorarioExcepcion(string mensaje) : base(mensaje) { }
    }
}
