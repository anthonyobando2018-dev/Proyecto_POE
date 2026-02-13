using CapaAplicacion.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
