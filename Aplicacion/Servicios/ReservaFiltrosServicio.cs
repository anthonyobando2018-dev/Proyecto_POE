using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;

namespace Aplicacion.Servicios
{
    public class ReservaFiltrosServicio
    {
        private readonly IReservaRepositorio _reservaRepo;

        public ReservaFiltrosServicio(IReservaRepositorio reservaRepo)
        {
            _reservaRepo = reservaRepo;
        }

        /* Filtra las reservas dentro de un rango de fecha */
        public List<Reserva> FiltrarPorRangoDeFecha(
            DateOnly? fechaMin = null, 
            DateOnly? fechaMax = null,
            int? estado = null)
        {
            var parametros = new FiltroReserva(
                fechaLimiteInferior: fechaMin, 
                fechaLimiteSuperior: fechaMax,
                estado: estado
                );

            return _reservaRepo.Buscar(parametros);
        }

        public List<Reserva> FiltrarPorParametros(
            Guid? idDocente = null,
            Guid? idLaboratorio = null,
            DateOnly? fechaMin = null,
            DateOnly? fechaMax = null,
            int? estado = null)
        {
            var parametros = new FiltroReserva(
                docenteId: idDocente,
                laboratorioId: idLaboratorio,
                fechaLimiteInferior: fechaMin,
                fechaLimiteSuperior: fechaMax,
                estado: estado
                );

            return _reservaRepo.Buscar(parametros);
        }
    }
}
