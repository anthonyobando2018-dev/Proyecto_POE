using Dominio.Entidades;
using Dominio.Filtros;

namespace Dominio.Repositorios
{
    public interface IReservaRepositorio
    {
        Guid Guardar(Reserva reserva);
        Reserva? ObtenerPorId(Guid id);
        List<Reserva> Buscar(FiltroReserva filtroReservas);
        bool Actualizar(Reserva reservaActualizada);
        bool Eliminar(Guid id);
    }
}
