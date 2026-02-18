using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;
using Persistencia.AccesoDatos;
using System.Data;

namespace Persistencia.Repositorios
{
    public class LaboratorioDBRepositorio : ILaboratorioRepositorio
    {
        private readonly SQLManagement _dbQueryManager;

        public LaboratorioDBRepositorio(SQLManagement sqlManagement)
        {
            _dbQueryManager = sqlManagement;
        }

        public Guid Guardar(Laboratorio laboratorio)
        {
            var id_generado = _dbQueryManager.EjecutarSP_Scalar("sp_insertar_laboratorio", (comando) =>
            {
                comando.Parameters.Add("@p_nombre", SqlDbType.VarChar).Value = laboratorio.Nombre;
                comando.Parameters.Add("@p_capacidad", SqlDbType.Int).Value = laboratorio.Capacidad;
            });

            return Guid.Parse(id_generado.ToString());
        }

        public bool Actualizar(Laboratorio laboratorioActualizado)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_actualizar_laboratorio", (comando) =>
            {
                comando.Parameters.Add("@p_id_laboratorio", SqlDbType.VarChar).Value = laboratorioActualizado.Id.ToString();
                comando.Parameters.Add("@p_nombre", SqlDbType.VarChar).Value = laboratorioActualizado.Nombre;
                comando.Parameters.Add("@p_capacidad", SqlDbType.Int).Value = laboratorioActualizado.Capacidad;
                comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = laboratorioActualizado.Estado;
            });

            return resultado;
        }

        public List<Laboratorio> Buscar(FiltroLaboratorio filtroLaboratorios)
        {
            var laboratorios = _dbQueryManager.EjecutaSP_Query("sp_buscar_laboratorio", (comando) =>
            {
                if (filtroLaboratorios.Nombre != null)
                    comando.Parameters.Add("@p_nombre", SqlDbType.VarChar).Value = filtroLaboratorios.Nombre;
                if (filtroLaboratorios.Estado != null)
                    comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = filtroLaboratorios.Estado;
            });

            return MapearTablaLaboratorios(laboratorios);
        }

        public bool Eliminar(Guid id)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_eliminar_laboratorio", (comando) =>
            {
                comando.Parameters.Add("@p_id_laboratorio", SqlDbType.VarChar).Value = id.ToString();
            });

            return resultado;
        }

        public Laboratorio? ObtenerPorId(Guid id)
        {
            var laboratorio = _dbQueryManager.EjecutaSP_Query("sp_obtener_laboratorio_por_id", (comando) =>
            {
                comando.Parameters.Add("@p_id_laboratorio", SqlDbType.VarChar).Value = id.ToString();
            });

            return laboratorio.Rows.Count > 0 ? MapearLaboratorio(laboratorio.Rows[0]) : null;
        }

        private List<Laboratorio> MapearTablaLaboratorios(DataTable tabla)
        {
            var listaLaboratorios = new List<Laboratorio>();

            foreach (DataRow fila in tabla.Rows)
            {
                Laboratorio laboratorio = MapearLaboratorio(fila);

                listaLaboratorios.Add(laboratorio);
            }

            return listaLaboratorios;
        }

        private Laboratorio MapearLaboratorio(DataRow fila)
        {
            Guid idLaboratorio = Guid.Parse(fila["id_laboratorio"].ToString() ?? string.Empty);
            string nombre = fila["nombre"].ToString() ?? string.Empty;
            int capacidad = Convert.ToInt32(fila["capacidad"].ToString());
            int estado = Convert.ToInt32(fila["estado"].ToString());

            return new Laboratorio(idLaboratorio, nombre, capacidad, estado);
        }
    }
}