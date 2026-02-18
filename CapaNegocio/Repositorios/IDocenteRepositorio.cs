using Dominio.Entidades;
using Dominio.Filtros;

namespace Dominio.Repositorios
{
    public interface IDocenteRepositorio
    {
        Guid Guardar(Docente docente);
        Docente? ObtenerPorCedula(string cedula);
        Docente? ObtenerPorId(Guid id);
        List<Docente> Buscar(FiltroDocente filtroDocentes);
        bool Actualizar(Docente docenteActualizado);
        bool Eliminar(Guid id);
    }
}
