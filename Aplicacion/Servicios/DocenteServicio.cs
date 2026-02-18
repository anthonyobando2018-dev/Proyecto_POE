using Dominio.Repositorios;
using Dominio.Entidades;
using Dominio.Filtros;

namespace Aplicacion.Servicios
{
    public class DocenteServicio
    {
        private readonly IDocenteRepositorio _docenteRepo;

        public DocenteServicio(IDocenteRepositorio docenteRepo)
        {
            _docenteRepo = docenteRepo;
        }

        public Guid Registrar(string cedula, string nombres, string apellidos, string especialidad)
        {
            ValidarCedulaDuplicada(cedula);
            Docente nuevoDocente = new Docente(cedula, nombres, apellidos, especialidad);
            return _docenteRepo.Guardar(nuevoDocente);
        }

        public void ActualizarDatos(Guid idDocente, string nombres, string apellidos, string especialidad)
        {
            Docente docente = BuscarPorId(idDocente);
            docente.CambiarNombres(nombres);
            docente.CambiarApellidos(apellidos);
            docente.CambiarEspecialidad(especialidad);
            _docenteRepo.Actualizar(docente);
        }

        public List<Docente> Buscar(
            string? nombres = null, 
            string? apellidos = null, 
            string? especialidad = null,
            int? estado = null)
        {
            var parametros = new FiltroDocente()
            {
                Nombres = nombres,
                Apellidos = apellidos,
                Especialidad = especialidad,
                Estado = estado
            };
            return _docenteRepo.Buscar(parametros);
        }

        public bool Inactivar(Guid idDocente)
        {
            Docente docente = BuscarPorId(idDocente);
            docente.Estado = 0;
            return _docenteRepo.Actualizar(docente);
        }

        public bool Activar(Guid idDocente)
        {
            Docente docente = BuscarPorId(idDocente);
            docente.Estado = 1;
            return _docenteRepo.Actualizar(docente);
        }

        public Docente BuscarPorCedula(string cedula)
        {
            return _docenteRepo.ObtenerPorCedula(cedula) ?? throw new ApplicationException("Docente no encontrado con esa cedula.");
        }

        internal Docente BuscarPorId(Guid idDocente)
        {
            return _docenteRepo.ObtenerPorId(idDocente) ?? throw new ApplicationException("Docente no encontrado con ese id.");
        }

        private void ValidarCedulaDuplicada(string cedula)
        {
            if (_docenteRepo.ObtenerPorCedula(cedula) != null)
                throw new ApplicationException("La cedula usada ya se encuentra registrada.");
        }
    }
}
