using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;
using Persistencia.AccesoDatos;
using System.Data;

namespace Persistencia.Repositorios
{
    public class ReservaDBRepositorio : IReservaRepositorio
    {
        private readonly SQLManagement _dbQueryManager;

        public ReservaDBRepositorio(SQLManagement sqlManagement)
        {
            _dbQueryManager = sqlManagement;
        }

        public Guid Guardar(Reserva reserva)
        {
            var id_generado = _dbQueryManager.EjecutarSP_Scalar("sp_insertar_reserva", (comando) =>
            {
                comando.Parameters.Add("@p_id_docente", SqlDbType.Int).Value = reserva.DocenteId;
                comando.Parameters.Add("@p_id_laboratorio", SqlDbType.Int).Value = reserva.LaboratorioId;
                comando.Parameters.Add("@p_asunto", SqlDbType.VarChar).Value = reserva.Asunto;
                comando.Parameters.Add("@p_cantidad_estudiantes", SqlDbType.Int).Value = reserva.CantidadEstudiantes;
                comando.Parameters.Add("@p_fecha_reserva", SqlDbType.Date).Value = DateTime.Parse(reserva.FechaReserva.ToString() ?? string.Empty);
                comando.Parameters.Add("@p_hora_inicio", SqlDbType.Time).Value = reserva.Horario.HoraInicio;
                comando.Parameters.Add("@p_hora_fin", SqlDbType.Time).Value = reserva.Horario.HoraFin;
            });

            return Guid.Parse(id_generado.ToString());
        }

        public bool Actualizar(Reserva reservaActualizada)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_actualizar_reservaActualizada", (comando) =>
            {
                comando.Parameters.Add("@p_id_reservaActualizada", SqlDbType.VarChar).Value = reservaActualizada.Id.ToString();
                comando.Parameters.Add("@p_id_docente", SqlDbType.Int).Value = reservaActualizada.DocenteId.ToString();
                comando.Parameters.Add("@p_id_laboratorio", SqlDbType.Int).Value = reservaActualizada.LaboratorioId.ToString();
                comando.Parameters.Add("@p_asunto", SqlDbType.VarChar).Value = reservaActualizada.Asunto;
                comando.Parameters.Add("@p_cantidad_estudiantes", SqlDbType.Int).Value = reservaActualizada.CantidadEstudiantes;
                comando.Parameters.Add("@p_fecha_reserva", SqlDbType.Date).Value = DateTime.Parse(reservaActualizada.FechaReserva.ToString() ?? string.Empty);
                comando.Parameters.Add("@p_hora_inicio", SqlDbType.Time).Value = reservaActualizada.Horario.HoraInicio;
                comando.Parameters.Add("@p_hora_fin", SqlDbType.Time).Value = reservaActualizada.Horario.HoraFin;
                comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = reservaActualizada.Estado;
            });

            return resultado;
        }

        public List<Reserva> Buscar(FiltroReserva filtroReservas)
        {
            var reservas = _dbQueryManager.EjecutaSP_Query("sp_buscar_reserva", (comando) =>
            {
                if (filtroReservas.DocenteId != null)
                    comando.Parameters.Add("@p_id_docente", SqlDbType.Int).Value = filtroReservas.DocenteId.ToString();
                if (filtroReservas.LaboratorioId != null)
                    comando.Parameters.Add("@p_id_laboratorio", SqlDbType.Int).Value = filtroReservas.LaboratorioId.ToString();
                if (filtroReservas.FechaEspecifica != null)
                    comando.Parameters.Add("@p_fecha_especifica", SqlDbType.Date).Value = DateTime.Parse(filtroReservas.FechaEspecifica.ToString() ?? string.Empty);
                if (filtroReservas.FechaLimiteInferior != null)
                    comando.Parameters.Add("@p_fecha_minima", SqlDbType.Date).Value = DateTime.Parse(filtroReservas.FechaLimiteInferior.ToString() ?? string.Empty);
                if (filtroReservas.FechaLimiteSuperior != null)
                    comando.Parameters.Add("@p_fecha_maxima", SqlDbType.Date).Value = DateTime.Parse(filtroReservas.FechaLimiteSuperior.ToString() ?? string.Empty);
                if (filtroReservas.Estado != null)
                    comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = filtroReservas.Estado;
            });

            return MapearTablaReservas(reservas);
        }

        public bool Eliminar(Guid id)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_eliminar_reserva", (comando) =>
            {
                comando.Parameters.Add("@p_id_reserva", SqlDbType.VarChar).Value = id.ToString();
            });

            return resultado;
        }

        public Reserva? ObtenerPorId(Guid id)
        {
            var reserva = _dbQueryManager.EjecutaSP_Query("sp_obtener_reserva_por_id", (comando) =>
            {
                comando.Parameters.Add("@p_id_reserva", SqlDbType.VarChar).Value = id.ToString();
            });

            return reserva.Rows.Count > 0 ? MapearReserva(reserva.Rows[0]) : null;
        }

        private List<Reserva> MapearTablaReservas(DataTable tabla)
        {
            var listaReservas = new List<Reserva>();

            foreach (DataRow fila in tabla.Rows)
            {
                Reserva reserva = MapearReserva(fila);

                listaReservas.Add(reserva);
            }

            return listaReservas;
        }

        private Reserva MapearReserva(DataRow fila)
        {
            Guid idReserva = Guid.Parse(fila["id_reserva"].ToString() ?? string.Empty);
            Guid idDocente = Guid.Parse(fila["id_docente"].ToString() ?? string.Empty);
            Guid idLaboratorio = Guid.Parse(fila["id_laboratorio"].ToString() ?? string.Empty);
            string asunto = fila["asunto"].ToString() ?? string.Empty;
            int cantidadEstudiantes = Convert.ToInt32(fila["cantidad_estudiantes"].ToString());
            DateOnly fechaReserva = DateOnly.Parse(fila["fecha_reserva"].ToString() ?? string.Empty);
            TimeOnly horaInicio = TimeOnly.Parse(fila["fecha_inicio"].ToString() ?? string.Empty);
            TimeOnly horaFin = TimeOnly.Parse(fila["fecha_fin"].ToString() ?? string.Empty);
            int estado = Convert.ToInt32(fila["estado"].ToString());

            return new Reserva(idReserva, idDocente, idLaboratorio, asunto, cantidadEstudiantes, fechaReserva, new BloqueHorario(horaInicio, horaFin), estado);
        }
    }
}