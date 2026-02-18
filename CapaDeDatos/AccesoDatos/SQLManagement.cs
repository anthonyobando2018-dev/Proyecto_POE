using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace Persistencia.AccesoDatos
{
    public class SQLManagement
    {
        private readonly DBConnection _dbConnection;

        public SQLManagement(DBConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        // consulta que modifica la base datos y no retorna valores (delete, update)
        internal bool EjecutaSP_NonQuery(string nombre_sp, Action<SqlCommand> parametros)
        {
            using (var connection = _dbConnection.CrearConexion())
            {
                using (var command = new SqlCommand(nombre_sp, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    parametros.Invoke(command);

                    connection.Open();

                    int affectedRows = command.ExecuteNonQuery();

                    connection.Close();

                    return affectedRows > 0;
                }
            }
        }

        // consulta que trae datos de la base de datos (SELECT)
        internal DataTable EjecutaSP_Query(string nombre_sp, Action<SqlCommand> parametros)
        {
            using (var connection = _dbConnection.CrearConexion())
            {
                using (var command = new SqlCommand(nombre_sp, connection))
                {
                    command.CommandType= CommandType.StoredProcedure;

                    parametros.Invoke(command);

                    using (var table = new DataTable())
                    {
                        connection.Open();

                        using (var reader = command.ExecuteReader())
                        {   
                        
                            table.Load(reader);

                            connection.Close();

                            return table;
                        }
                    }
                }
            }
        }

        // consulta que inserta datos y retorna id
        internal int EjecutarSP_Scalar(string nombre_sp, Action<SqlCommand> parametros)
        {
            using (var connection = _dbConnection.CrearConexion())
            {
                using (var command = new SqlCommand(nombre_sp, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    parametros.Invoke(command);

                    connection.Open();

                    var id_generado = command.ExecuteScalar();

                    connection.Close();

                    return Convert.ToInt32(id_generado);
                }
            }
        }
    }
}
