using Dominio.Excepciones;
using System.Text.RegularExpressions;

namespace Dominio.Entidades
{
    public class Reserva
    {
        // Propiedades de la clase Reserva
        public Guid Id { get; private set; }
        public Guid DocenteId { get; private set; }
        public Guid LaboratorioId { get; private set; }
        public string Asunto { get; set; }
        public int CantidadEstudiantes { get; private set; }
        public DateOnly FechaReserva { get; private set; } // DateOnly para guardar fecha formato yyyy-mm-dd
        public BloqueHorario Horario { get; private set; } // Guardar hora de inicio y hora de fin
        public int Estado { get; private set; }

        // constructor parametrizado
        public Reserva(
            Guid idDocente,
            Guid idLaboratorio,
            string asunto,
            int cantidadEstudiantes,
            DateOnly fechaReserva,
            BloqueHorario bloqueHorario)
        {
            ValidarDatosDeReserva(asunto, cantidadEstudiantes, fechaReserva, bloqueHorario);

            DocenteId = idDocente;
            LaboratorioId = idLaboratorio;
            Asunto = asunto;
            CantidadEstudiantes = cantidadEstudiantes;
            FechaReserva = fechaReserva;
            Horario = bloqueHorario;
            Estado = 1;
        }

        // constructor parametrizado
        public Reserva(
            Guid idReserva,
            Guid idDocente,
            Guid idLaboratorio,
            string asunto,
            int cantidadEstudiantes,
            DateOnly fechaReserva,
            BloqueHorario bloqueHorario,
            int estado)
        {
            ValidarDatosDeReserva(asunto, cantidadEstudiantes, fechaReserva, bloqueHorario);

            Id = idReserva;
            DocenteId = idDocente;
            LaboratorioId = idLaboratorio;
            Asunto = asunto;
            CantidadEstudiantes = cantidadEstudiantes;
            FechaReserva = fechaReserva;
            Horario = bloqueHorario;
            Estado = estado;
        }

        public void ValidarDatosDeReserva(string asunto, int cantidadEstudiantes, DateOnly fechaReserva, BloqueHorario bloqueHorario)
        {
            ValidarAsuntoDeReserva(asunto);
            ValidarCantidadDeEstudiantes(cantidadEstudiantes);
            ValidarFechaDeReserva(fechaReserva);
            ValidarBloqueHorario(bloqueHorario);
        }

        public void CambiarDocente(Guid idDocente)
        {
            DocenteId = idDocente;
        }

        public void CambiarLaboratorio(Guid idLaboratorio)
        {
            LaboratorioId = idLaboratorio;
        }

        public void CambiarAsunto(string asunto)
        {
            ValidarAsuntoDeReserva(asunto);
            Asunto = asunto;
        }

        public void CambiarFechaDeReserva(DateOnly fechaReserva)
        {
            ValidarFechaDeReserva(fechaReserva);
            FechaReserva = fechaReserva;
        }

        public void CambiarCantidadDeEstudiantes(int cantidadEstudiantes)
        {
            CantidadEstudiantes = cantidadEstudiantes;
        }

        public void CambiarBloqueHorario(BloqueHorario bloqueHorario)
        {
            ValidarBloqueHorario(bloqueHorario);
            Horario = bloqueHorario;
        }

        public void Cancelar()
        {
            if (Estado != 1)
                throw new ApplicationException("La reserva no se puede cancelar porque: ya está cancelada o finalizada.");
            Estado = 0;
        }

        public void Finalizar()
        {
            if (Estado != 1)
                throw new ApplicationException("La reserva no se puede cancelar porque: está cancelada o ya finalizada.");
            Estado = 3;
        }


        private void ValidarBloqueHorario(BloqueHorario horario)
        {
            if (horario.HoraInicio.AddMinutes(30) > horario.HoraFin || horario.HoraInicio.AddHours(2) < horario.HoraFin)
                throw new ReservaExcepcion("La sesion minima de una reserva es de minimo 30 minutos y maximo 2 horas");
        }

        private void ValidarFechaDeReserva(DateOnly fechaReserva)
        {
            if (fechaReserva < DateOnly.FromDateTime(DateTime.Now))
                throw new ReservaExcepcion("No se puede reservar una reserva antes de la fecha actual.");
        }

        private void ValidarAsuntoDeReserva(string asunto)
        {
            string patronAsunto = @"^[A-Za-zÁÉÍÓÚÜáéíóúüÑñ\s]{10,100}$";
            if (!Regex.IsMatch(asunto, patronAsunto))
                throw new ReservaExcepcion("El asunto de la reserva no tienen un formato valido!");
        }

        private void ValidarCantidadDeEstudiantes(int cantidadEstudiantes)
        {
            if (cantidadEstudiantes <= 10 || cantidadEstudiantes > 100)
                throw new ReservaExcepcion("La cantidad de estudiantes de la reserva debe ser entre 10 minimo y maximo 100!");
        }

        public override string ToString()
        {
            string estado = Estado == 1 ? "Activa" : (Estado == 2 ? "Cancelada" : "Finalizada");
            return $"{Id};{DocenteId};{LaboratorioId};{Asunto};{CantidadEstudiantes};{FechaReserva};{Horario};{Estado}";
        }
    }
}
