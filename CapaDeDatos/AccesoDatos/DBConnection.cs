using Microsoft.Data.SqlClient;


namespace Persistencia.AccesoDatos
{
    public class DBConnection
    {
        private readonly string _dbConnectionString;

        public DBConnection(string dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        internal SqlConnection CrearConexion()
        {
            return new SqlConnection(_dbConnectionString);
        }
    }
}
