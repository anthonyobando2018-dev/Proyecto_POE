using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;

namespace Aplicacion.Servicios
{
    public class ReservaServicio
    {
        private readonly IReservaRepositorio _reservaRepo;
        private readonly ReservaValidadorServicio _reservaValidador;

        public ReservaServicio(
            IReservaRepositorio reservaRepo,
            ILaboratorioRepositorio laboratorioRepo
            )
        {
            _reservaRepo = reservaRepo;
            _reservaValidador = new ReservaValidadorServicio(reservaRepo, laboratorioRepo);
        }

        public Guid Reservar(
            Guid idDocente, 
            Guid idLaboratorio, 
            string asunto, 
            int cantidadEstudiantes, 
            DateOnly fechaReserva, 
            TimeOnly horaInicio, 
            TimeOnly horaFin)
        {
            _reservaValidador.ValidarReservaNoSolapada(idDocente, idLaboratorio, fechaReserva, horaInicio, horaFin);
            _reservaValidador.ValidarReservaNoExcedeCapacidadDeLaboratorio(idLaboratorio, cantidadEstudiantes);
            Reserva nuevoReserva = new Reserva(idDocente, idLaboratorio, asunto, cantidadEstudiantes, fechaReserva, new BloqueHorario(horaInicio, horaFin));
            return _reservaRepo.Guardar(nuevoReserva);
        }

        public bool ActualizarDatos(
            Guid idReserva,
            Guid idDocente,
            Guid idLaboratorio, 
            string asunto, 
            int cantidadEstudiantes, 
            DateOnly fechaReserva, 
            TimeOnly horaInicio, 
            TimeOnly horaFin)
        {
            _reservaValidador.ValidarReservaNoSolapada(idDocente, idLaboratorio, fechaReserva, horaInicio, horaFin, idReserva);
            _reservaValidador.ValidarReservaNoExcedeCapacidadDeLaboratorio(idLaboratorio, cantidadEstudiantes);

            Reserva reserva = BuscarPorId(idReserva);
            reserva.CambiarDocente(idDocente);
            reserva.CambiarLaboratorio(idLaboratorio);
            reserva.CambiarAsunto(asunto);
            reserva.CambiarCantidadDeEstudiantes(cantidadEstudiantes);
            reserva.CambiarFechaDeReserva(fechaReserva);
            reserva.CambiarBloqueHorario(new BloqueHorario(horaInicio, horaFin));

            return _reservaRepo.Actualizar(reserva);
        }

        public List<Reserva> Buscar(
            Guid? idDocente = null,
            Guid? idLaboratorio = null,
            DateOnly? fechaEspecifica = null,
            int? estado = null
            )
        {
            FiltroReserva parametros = new FiltroReserva(
                docenteId: idDocente,
                laboratorioId: idLaboratorio,
                fechaEspecifica: fechaEspecifica,
                estado: estado
                );

            return _reservaRepo.Buscar(parametros);
        }

        public void Cancelar(Guid idReserva)
        {
            Reserva reserva = BuscarPorId(idReserva);
            reserva.Cancelar();
            _reservaRepo.Actualizar(reserva);
        }

        public void Finalizar(Guid idReserva)
        {
            Reserva reserva = BuscarPorId(idReserva);
            reserva.Finalizar();
            _reservaRepo.Actualizar(reserva);
        }        
        
        internal Reserva BuscarPorId(Guid idReserva)
        {
            return _reservaRepo.ObtenerPorId(idReserva) 
                ?? throw new ApplicationException("Reserva no encontrado con ese id.");
        }
    }
}
