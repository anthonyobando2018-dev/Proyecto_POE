using Dominio.Entidades;
using Dominio.Filtros;
using Dominio.Repositorios;
using Persistencia.AccesoDatos;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Persistencia.Repositorios
{
    public class DocenteDBRepositorio : IDocenteRepositorio
    {
        private readonly SQLManagement _dbQueryManager;

        public DocenteDBRepositorio(SQLManagement sqlManagement)
        {
            _dbQueryManager = sqlManagement;
        }

        public Guid Guardar(Docente docente)
        {
            var id_generado = _dbQueryManager.EjecutarSP_Scalar("sp_insertar_docente", (comando) =>
            {
                comando.Parameters.Add("@p_nombres", SqlDbType.VarChar).Value = docente.Nombres;
                comando.Parameters.Add("@p_apellidos", SqlDbType.VarChar).Value = docente.Apellidos;
                comando.Parameters.Add("@p_cedula", SqlDbType.VarChar).Value = docente.Cedula;
                comando.Parameters.Add("@p_especialidad", SqlDbType.VarChar).Value = docente.Especialidad;
            });

            return Guid.Parse(id_generado.ToString());
        }

        public bool Actualizar(Docente docenteActualizado)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_actualizar_docente", (comando) =>
            {
                comando.Parameters.Add("@p_id_docente", SqlDbType.VarChar).Value = docenteActualizado.Id.ToString();
                comando.Parameters.Add("@p_nombres", SqlDbType.VarChar).Value = docenteActualizado.Nombres;
                comando.Parameters.Add("@p_apellidos", SqlDbType.VarChar).Value = docenteActualizado.Apellidos;
                comando.Parameters.Add("@p_cedula", SqlDbType.VarChar).Value = docenteActualizado.Cedula;
                comando.Parameters.Add("@p_especialidad", SqlDbType.VarChar).Value = docenteActualizado.Especialidad;
                comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = docenteActualizado.Estado;
            });

            return resultado;
        }

        public List<Docente> Buscar(FiltroDocente filtroDocentes)
        {
            var docentes = _dbQueryManager.EjecutaSP_Query("sp_buscar_docente", (comando) =>
            {
                if (filtroDocentes.Nombres != null)
                    comando.Parameters.Add("@p_nombres", SqlDbType.VarChar).Value = filtroDocentes.Nombres;
                if (filtroDocentes.Apellidos != null)
                    comando.Parameters.Add("@p_apellidos", SqlDbType.VarChar).Value = filtroDocentes.Apellidos;
                if (filtroDocentes.Especialidad != null)
                    comando.Parameters.Add("@p_especialidad", SqlDbType.VarChar).Value = filtroDocentes.Especialidad;
                if (filtroDocentes.Estado != null)
                    comando.Parameters.Add("@p_estado", SqlDbType.Int).Value = filtroDocentes.Estado;
            });

            return MapearTablaDocentes(docentes);
        }

        public bool Eliminar(Guid id)
        {
            var resultado = _dbQueryManager.EjecutaSP_NonQuery("sp_eliminar_docente", (comando) =>
            {
                comando.Parameters.Add("@p_id_docente", SqlDbType.VarChar).Value = id.ToString();
            });

            return resultado;
        }

        public Docente? ObtenerPorCedula(string cedula)
        {
            var docente = _dbQueryManager.EjecutaSP_Query("sp_obtener_docente_por_cedula", (comando) =>
            {
                comando.Parameters.Add("@p_cedula", SqlDbType.VarChar).Value = cedula;
            });

            return docente.Rows.Count > 0 ? MapearDocente(docente.Rows[0]) : null;
        }

        public Docente? ObtenerPorId(Guid id)
        {
            var docente = _dbQueryManager.EjecutaSP_Query("sp_obtener_docente_por_id", (comando) =>
            {
                comando.Parameters.Add("@p_id_docente", SqlDbType.VarChar).Value = id.ToString();
            });

            return docente.Rows.Count > 0 ? MapearDocente(docente.Rows[0]) : null;
        } 

        private List<Docente> MapearTablaDocentes(DataTable tabla)
        {
            var listaDocentes = new List<Docente>();

            foreach (DataRow fila in tabla.Rows)
            {
                Docente docente = MapearDocente(fila);

                listaDocentes.Add(docente);
            }

            return listaDocentes;
        }

        private Docente MapearDocente(DataRow fila)
        {
            Guid idDocente = Guid.Parse(fila["id_docente"].ToString() ?? string.Empty);
            string cedula = fila["cedula"].ToString() ?? string.Empty;
            string nombres = fila["nombres"].ToString() ?? string.Empty;
            string apellidos = fila["apellidos"].ToString() ?? string.Empty;
            string especialidad = fila["especialidad"].ToString() ?? string.Empty;
            int estado = Convert.ToInt32(fila["estado"].ToString());

            return new Docente(idDocente, cedula, nombres, apellidos, especialidad, estado);
        }
    }
}