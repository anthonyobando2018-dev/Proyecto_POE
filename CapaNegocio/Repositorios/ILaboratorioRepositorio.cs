using Dominio.Entidades;
using Dominio.Filtros;

namespace Dominio.Repositorios
{
    public interface ILaboratorioRepositorio
    {
        Guid Guardar(Laboratorio laboratorio);
        Laboratorio? ObtenerPorId(Guid id);
        List<Laboratorio> Buscar(FiltroLaboratorio filtroLaboratorios);
        bool Actualizar(Laboratorio laboratorioActualizada);
        bool Eliminar(Guid id);
    }
}
