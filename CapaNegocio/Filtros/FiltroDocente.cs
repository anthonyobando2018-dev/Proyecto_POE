using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Filtros
{
    public class FiltroDocente
    {
        public string? Nombres { get; set; } = null;
        public string? Apellidos {  get; set; } = null;
        public string? Especialidad {  get; set; } = null;
        public int? Estado {  get; set; } = null;
    }
}
