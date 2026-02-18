using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dominio.Excepciones;

namespace Dominio.Filtros
{
    public class FiltroReserva
    {
        public Guid? DocenteId { get; set; } = null;
        public Guid? LaboratorioId { get; set; } = null;
        public DateOnly? FechaEspecifica { get; set; } = null;
        public DateOnly? FechaLimiteInferior { get; set; } = null;
        public DateOnly? FechaLimiteSuperior { get; set; } = null;
        public int? Estado { get; set; } = null;

        public FiltroReserva(
            Guid? docenteId = null,
            Guid? laboratorioId = null,
            DateOnly? fechaEspecifica = null,
            DateOnly? fechaLimiteInferior = null,
            DateOnly? fechaLimiteSuperior = null,
            int? estado = null)
        {
            if (fechaLimiteInferior is DateOnly min && fechaLimiteSuperior is DateOnly max)
                ValidarRangoValidoDeFecha(min, max);   
        }

        private void ValidarRangoValidoDeFecha(DateOnly fechaMin, DateOnly fechaMax)
        {
            if (fechaMin > fechaMax)
                throw new FiltroExcepcion("La fecha minima no puede ser menor que la fecha maxima.");
        }
    }
}
