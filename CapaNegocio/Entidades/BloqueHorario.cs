using Dominio.Excepciones;

namespace Dominio.Entidades
{
    public class BloqueHorario
    {
        public TimeOnly HoraInicio { get; private set; }
        public TimeOnly HoraFin {  get; private set; }

        public BloqueHorario(TimeOnly horaInicio, TimeOnly horaFin) 
        {
            ValidarFranjaHoraria(horaInicio, horaFin);

            HoraInicio = horaInicio;
            HoraFin = horaFin;
        }

        private void ValidarFranjaHoraria(TimeOnly horaInicio, TimeOnly horaFin)
        {
            if (horaInicio >= horaFin)
                throw new BloqueHorarioExcepcion("La hora de inicio del rango horario no puede ser mayor o igual que la hora de fin!");
        }

        public override string ToString()
        {
            return $"{HoraInicio}-{HoraFin}";
        }
    }
}
