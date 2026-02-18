using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;

namespace Aplicacion.Servicios
{
    public class LaboratorioServicio
    {
        private readonly ILaboratorioRepositorio _laboratorioRepo;

        public LaboratorioServicio(ILaboratorioRepositorio laboratorioRepo)
        {
            _laboratorioRepo = laboratorioRepo;
        }

        public Guid Registrar(string nombre, int capacidadMaxima)
        {
            Laboratorio nuevoLaboratorio = new Laboratorio(nombre, capacidadMaxima);
            return _laboratorioRepo.Guardar(nuevoLaboratorio);
        }

        public void ActualizarDatos(Guid idLaboratorio, string nombre, int capacidadMaxima)
        {
            Laboratorio laboratorio = BuscarPorId(idLaboratorio);
            laboratorio.CambiarNombre(nombre);
            laboratorio.CambiarCapacidad(capacidadMaxima);
            _laboratorioRepo.Actualizar(laboratorio);
        }

        public List<Laboratorio> Buscar(
            string? nombre = null,
            int? estado = null)
        {
            var parametros = new FiltroLaboratorio()
            {
                Nombre = nombre,
                Estado = estado
            };
            return _laboratorioRepo.Buscar(parametros);
        }

        public bool Inactivar(Guid idLaboratorio)
        {
            Laboratorio laboratorio = BuscarPorId(idLaboratorio);
            laboratorio.Estado = 0;
            return _laboratorioRepo.Actualizar(laboratorio);
        }

        public bool Activar(Guid idLaboratorio)
        {
            Laboratorio laboratorio = BuscarPorId(idLaboratorio);
            laboratorio.Estado = 1;
            return _laboratorioRepo.Actualizar(laboratorio);
        }

        internal Laboratorio BuscarPorId(Guid idLaboratorio)
        {
            return _laboratorioRepo.ObtenerPorId(idLaboratorio) 
                ?? throw new ApplicationException("Laboratorio no encontrado con ese id.");
        }
    }
}
