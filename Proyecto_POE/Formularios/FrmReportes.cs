using Aplicacion.Servicios;

namespace CapaPresentacion.Formularios
{
    public partial class FrmReportes : Form
    {
        private readonly ReporteServicio _reporteServicio;

        public FrmReportes(ReporteServicio reporteServicio)
        {
            InitializeComponent();
            _reporteServicio = reporteServicio;
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            try
            {
                var fechaInicioI = DateOnly.FromDateTime(DtpFechaInicio.Value);
                var fechaFinI = DateOnly.FromDateTime(DtpFechaFin.Value);
                rtbReserva.Text = _reporteServicio.GenerarReporte(fechaInicioI, fechaFinI);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            DtpFechaInicio.Value = DateTime.Now;
            DtpFechaFin.Value = DateTime.Now;
        }
    }
}
