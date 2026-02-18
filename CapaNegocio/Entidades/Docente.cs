using Dominio.Excepciones;
using System.Text.RegularExpressions;

namespace Dominio.Entidades
{
    public class Docente
    {
        public Guid Id { get; private set; }
        public string Cedula { get; private set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public string Especialidad {  get; private set; }
        public int Estado { get; set; }

        public Docente(Guid id, string cedula, string nombres, string apellidos, string especialidad, int estado)
        {
            ValidarDatosDeDocente(cedula, nombres, apellidos, especialidad);

            Id = id;
            Cedula = cedula;
            Nombres = nombres;
            Apellidos = apellidos;
            Especialidad = especialidad;
            Estado = estado;
        }

        public Docente(string cedula, string nombres, string apellidos, string especialidad)
        {
            ValidarDatosDeDocente(cedula, nombres, apellidos, especialidad);

            Cedula = cedula;
            Nombres = nombres;
            Apellidos = apellidos;
            Especialidad = especialidad;
        }

        private void ValidarDatosDeDocente(string cedula, string nombres, string apellidos, string especialidad)
        {
            ValidarCedula(cedula);
            ValidarNombres(nombres);
            ValidarApellidos(apellidos);
            ValidarEspecialidad(especialidad);
        }

        public void CambiarCedula(string cedula)
        {
            ValidarCedula(cedula);
            Cedula = cedula;
        }

        public void CambiarNombres(string nombres)
        {
            ValidarNombres(nombres);
            Nombres = nombres;
        }

        public void CambiarApellidos(string apellidos)
        {
            ValidarApellidos(apellidos);
            Apellidos = apellidos;
        }

        public void CambiarEspecialidad(string especialidad)
        {
            ValidarEspecialidad(especialidad);
            Especialidad = especialidad;
        }

        private void ValidarCedula(string cedula)
        {
            // verificar que la cedula sea de 10 caracteres numericos con expresiones regulares
            string patronCedula = @"^\d{10}$";
            if (!Regex.IsMatch(cedula, patronCedula))
                throw new DocenteExcepcion("La cedula debe tener 10 caracteres numericos!");
        }

        private void ValidarNombres(string nombres)
        {
            string patronNombres = @"^[A-Za-zÁÉÍÓÚÜáéíóúüÑñ\s]{3,100}$";
            if (!Regex.IsMatch(nombres, patronNombres))
                throw new DocenteExcepcion("Los nombres no tienen un formato valido!");
        }

        private void ValidarApellidos(string apellidos)
        {
            string patronApellidos = @"^[A-Za-zÁÉÍÓÚÜáéíóúüÑñ\s]{3,100}$";
            if (!Regex.IsMatch(apellidos, patronApellidos))
                throw new DocenteExcepcion("Los apellidos no tienen un formato valido!");
        }

        private void ValidarEspecialidad(string especialidad)
        {
            string patronEspecialidad = @"^[A-Za-zÁÉÍÓÚÜáéíóúüÑñ\s]{3,100}$";
            if (!Regex.IsMatch(especialidad, patronEspecialidad))
                throw new DocenteExcepcion("La especialidad del docente no tiene un formato valido!");
        }

        public override string ToString()
        {
            string estado = Estado == 1 ? "Activo" : "Inactivo";
            return $"{Id};{Cedula};{Nombres};{Apellidos};{Especialidad};{estado}";
        }
    }
}
