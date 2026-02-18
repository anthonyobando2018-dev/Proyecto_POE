
using Persistencia.AccesoDatos;
using Persistencia.Repositorios;
using Proyecto_POE;
using Aplicacion.Servicios;

namespace Presentacion
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            /* Inyeccion de dependencias */
            string cadena_conexion = @"Data Source=EMILIA-TOSCANO\SQLEXPRESS2025;Persist Security Info=False;User ID=sa;Password=genshin123;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0";
            
            
            DBConnection dbConexion = new DBConnection(cadena_conexion);
            SQLManagement sqlManagement = new SQLManagement(dbConexion);

            DocenteDBRepositorio docenteDBRepositorio = new DocenteDBRepositorio(sqlManagement);
            LaboratorioDBRepositorio laboratorioDBRepositorio = new LaboratorioDBRepositorio(sqlManagement);
            ReservaDBRepositorio reservaDBRepositorio = new ReservaDBRepositorio(sqlManagement);
            
            DocenteServicio docenteServicio = new DocenteServicio(docenteDBRepositorio);
            LaboratorioServicio laboratorioServicio = new LaboratorioServicio(laboratorioDBRepositorio);
            ReservaServicio reservaServicio = new ReservaServicio(reservaDBRepositorio, laboratorioDBRepositorio);
            ReservaFiltrosServicio reservaFiltroServicio = new ReservaFiltrosServicio(reservaDBRepositorio);
            ReporteServicio reporteServicio = new ReporteServicio(reservaFiltroServicio, laboratorioServicio, docenteServicio);
            
            Application.Run(new Form1(
                docenteServicio, 
                laboratorioServicio, 
                reservaServicio, 
                reservaFiltroServicio, 
                reporteServicio));
            //Application.Run(new FrmLogincs());
        }
    }
}