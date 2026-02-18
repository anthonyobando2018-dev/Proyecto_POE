using Dominio.Excepciones;
using System.Text.RegularExpressions;

namespace Dominio.Entidades
{
    public class Laboratorio
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }
        public int Capacidad { get; private set; }
        public int Estado {  get; set; }

        public Laboratorio(Guid id, string nombre, int capacidadMax, int estado)
        {
            ValidarDatosDeLaboratorio(nombre, capacidadMax);

            Id = id;
            Nombre = nombre;
            Capacidad = capacidadMax;
            Estado = estado;
        }

        // constructor usado para las consultas insert
        public Laboratorio(string nombre, int capacidadMax)
        {
            ValidarDatosDeLaboratorio(nombre, capacidadMax);

            Nombre = nombre;
            Capacidad = capacidadMax;
        }

        private void ValidarDatosDeLaboratorio(string nombre, int capacidadMax)
        {
            ValidarNombre(nombre);
            ValidarCapacidadMaxima(capacidadMax);
        }

        public void CambiarNombre(string nombre)
        {
            ValidarNombre(nombre);
            Nombre = nombre;
        }

        public void CambiarCapacidad(int capacidad)
        {
            ValidarCapacidadMaxima(capacidad);
            Capacidad = capacidad;
        }

        private void ValidarNombre(string nombre)
        {
            string patronNombre = @"^[A-Za-zÁÉÍÓÚÜáéíóúüÑñ\s]{10,100}$";
            if (!Regex.IsMatch(nombre, patronNombre))
                throw new LaboratorioExcepcion("El nombre del laboratorio no tienen un formato valido!");
        }

        private void ValidarCapacidadMaxima(int capacidadMaxima)
        {
            if (capacidadMaxima <= 10 || capacidadMaxima > 100)
                throw new LaboratorioExcepcion("La capacidad del laboratorio debe estar en un rango entre 10 y 100!");
        }

        public override string ToString()
        {
            string estado = Estado == 1 ? "Activo" : "Inactivo";
            return $"{Id};{Nombre};{Capacidad};{estado}";
        }
    } 
}


