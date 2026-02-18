using Persistencia.AccesoDatos;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Example();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        
        
        }

        private static void Example()
        {
            SQLManagement sql = new SQLManagement(
                new DBConnection(@"Data Source=ALAN\SQLEXPRESS2;Persist Security Info=False;User ID=administrador;Password=genshin123;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0"));
        }
    }
}
