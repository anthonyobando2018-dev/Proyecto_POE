using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;

namespace Aplicacion.Servicios
{
    internal class ReservaValidadorServicio
    {
        private readonly IReservaRepositorio _reservaRepo;
        private readonly ILaboratorioRepositorio _laboratorioRepo;

        public ReservaValidadorServicio(
            IReservaRepositorio reservaRepo,
            ILaboratorioRepositorio laboratorioRepo)
        {
            _reservaRepo = reservaRepo;
            _laboratorioRepo = laboratorioRepo;
        }

        /* Valida que la cantidad de estudiantes solicitada no exceda la capacidad del laboratorio */
        public void ValidarReservaNoExcedeCapacidadDeLaboratorio(Guid idLaboratorio, int cantidadEstudiantesSolicitada)
        {
            var labService = new LaboratorioServicio(_laboratorioRepo);
            Laboratorio laboratorioAReservar = labService.BuscarPorId(idLaboratorio);
            if (laboratorioAReservar.Capacidad < cantidadEstudiantesSolicitada)
                throw new ApplicationException("La cantidad de estudiantes de la reserva excede la capacidad del laboratorio.");
        }

        /* Validaciones varias que debe cumplir una nueva reserva */
        public void ValidarReservaNoSolapada(Guid idDocente, Guid idLaboratorio, DateOnly fechaReserva, TimeOnly horaInicio, TimeOnly horaFin, Guid? idReserva = null)
        {
            ValidarLaboratorioNoOcupado(idLaboratorio, fechaReserva, horaInicio, horaFin, idReserva);
            ValidarDocenteNoOcupado(idDocente, fechaReserva, horaInicio, horaFin, idReserva);
            ValidarDocenteNoReservaMismoLaboratorioMismaFecha(idDocente, idLaboratorio, fechaReserva, idReserva);
        }

        /* Valida que el laboratorio no este siendo reservado ya en la franja horaria de la nueva reserva */
        private void ValidarLaboratorioNoOcupado(Guid idLaboratorio, DateOnly fechaReserva, TimeOnly horaInicio, TimeOnly horaFin, Guid? idReservaExcluida)
        {
            FiltroReserva parametros = new FiltroReserva(
                laboratorioId: idLaboratorio, 
                fechaEspecifica: fechaReserva, 
                estado: 1
                );
            var reservas = FiltrarReservasValidas(parametros, idReservaExcluida);
            if (!ReservaEstaAntesODespues(horaInicio, horaFin, reservas))
                throw new ApplicationException("El laboratorio se encuentra ocupado en esa franja horaria.");
        }

        /* Valida que la nueva reserva no solape las reservas actuales del docente */
        private void ValidarDocenteNoOcupado(Guid idDocente, DateOnly fechaReserva, TimeOnly horaInicio, TimeOnly horaFin, Guid? idReservaExcluida)
        {
            FiltroReserva parametros = new FiltroReserva(
                docenteId: idDocente,
                fechaEspecifica: fechaReserva,
                estado: 1
                );
            var reservas = FiltrarReservasValidas(parametros, idReservaExcluida);
            if (!ReservaEstaAntesODespues(horaInicio, horaFin, reservas))
                throw new ApplicationException("El docente tiene reservas en esa franja horaria.");
        }

        /* Valida que el docente no reserve un mismo laboratorio en una misma fecha mas de una vez */
        private void ValidarDocenteNoReservaMismoLaboratorioMismaFecha(Guid idDocente, Guid idLaboratorio, DateOnly fechaReserva, Guid? idReservaExcluida)
        {
            FiltroReserva parametros = new FiltroReserva(        
                docenteId: idDocente,
                laboratorioId: idLaboratorio,
                fechaEspecifica: fechaReserva,
                estado: 1
                );
            var reservas = FiltrarReservasValidas(parametros, idReservaExcluida);

            if (reservas.Count > 0)
                throw new ApplicationException("El docente no puede reservar el mismo laboratorio mas de una vez el mismo dia.");
        }

        /* Verifica que la reserva entrante este antes o despues de las actuales */
        private bool ReservaEstaAntesODespues(TimeOnly horaInicio, TimeOnly horaFin, List<Reserva> reservasActuales)
        {
            return reservasActuales.All((reserva) =>
                (horaInicio < reserva.Horario.HoraInicio
                && horaFin <= reserva.Horario.HoraInicio)
                || horaInicio >= reserva.Horario.HoraFin);
        }

        private List<Reserva> FiltrarReservasValidas(FiltroReserva parametros, Guid? idReservaExcluida)
        {
            var reservas = _reservaRepo.Buscar(parametros);
            if (idReservaExcluida != null)
                reservas = reservas.FindAll(reserva => !reserva.Id.Equals(idReservaExcluida));
            return reservas;
        }
    }
}
