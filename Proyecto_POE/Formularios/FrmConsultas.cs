using CapaAplicacion.Servicios;
using CapaNegocio.Entidades;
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
    public partial class FrmConsultas : Form
    {
        private readonly ReservaFiltrosServicio _reservaFiltroServicio;
        private readonly LaboratorioServicio _laboratorioServicio;
        
        public FrmConsultas(
            ReservaFiltrosServicio reservaFiltroServicio,
            LaboratorioServicio laboratorioServicio)
        {
            InitializeComponent();
            _reservaFiltroServicio = reservaFiltroServicio; 
            _laboratorioServicio = laboratorioServicio;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FiltrarReservas();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ResetearControles();
        }

        private void FrmConsultas_Load(object sender, EventArgs e)
        {
            ResetearControles();
            CargarLaboratoriosComboBox();
            CargarReservaEstadosComboBox();
        }

        private void ResetearControles()
        {
            CmbLaboratorios.Enabled = false;
            CmbEstados.Enabled = false;
            DtpFechaMin.Enabled = false;
            DtpFechaMax.Enabled = false;
            ChkFiltroLaboratorio.Checked = false;
            ChkFiltroEstado.Checked = false;
            ChkFiltroFecha.Checked = false;
            ChkFiltroRangoFecha.Checked = false;
        }

        private void FiltrarReservas()
        {
            try
            {
                int? idLaboratorio = (ChkFiltroLaboratorio.Checked == true ? Convert.ToInt32(CmbLaboratorios.SelectedValue) : null);
                int? idEstado = (ChkFiltroEstado.Checked == true ? (CmbEstados.SelectedIndex + 1) : null); // 0 + 1 =`> primer estado
                DateOnly? fechaMin = ((ChkFiltroFecha.Checked == true || ChkFiltroRangoFecha.Checked == true ) ? DateOnly.FromDateTime(DtpFechaMin.Value) : null);
                DateOnly? fechaMax = (ChkFiltroRangoFecha.Checked == true ? DateOnly.FromDateTime(DtpFechaMax.Value) : null);
            
                var reservasFiltradas = _reservaFiltroServicio.FiltrarPorParametros(idLaboratorio: idLaboratorio, idEstado: idEstado, fechaReservaMin: fechaMin, fechaReservaMax: fechaMax);

                CargarReservasFiltradas(reservasFiltradas);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void CargarReservasFiltradas(List<Reserva> reservasFiltradas)
        {
            DgvReservas.DataSource = null;
            DgvReservas.DataSource = reservasFiltradas;
        }

        private void CargarLaboratoriosComboBox()
        {
            try
            {
                CmbLaboratorios.DataSource = null;
                var laboratorio = _laboratorioServicio.ListarTodos(1);
                CmbLaboratorios.DataSource = laboratorio;
                CmbLaboratorios.DisplayMember = "nombre";
                CmbLaboratorios.ValueMember = "idLaboratorio";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CargarReservaEstadosComboBox()
        {
            try
            {
                CmbEstados.DataSource = null;
                CmbEstados.DataSource = new string[] {"Activo", "Cancelada", "Finalizada"};
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ChkFiltroLaboratorio_CheckedChanged(object sender, EventArgs e)
        {
            CmbLaboratorios.Enabled = ChkFiltroLaboratorio.Checked;
        }

        private void ChkFiltroEstado_CheckedChanged(object sender, EventArgs e)
        {
            CmbEstados.Enabled = ChkFiltroEstado.Checked;
        }

        private void ChkFiltroFecha_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkFiltroFecha.Checked)
            {
                LbFechaInicial.Text = "Fecha de reserva";
                ChkFiltroRangoFecha.Checked = false;
                DtpFechaMin.Enabled = true;
            }
            else
            {
                DtpFechaMin.Enabled = false;
            }
        }

        private void ChkFiltroRangoFecha_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkFiltroRangoFecha.Checked)
            {
                LbFechaInicial.Text = "Fecha Desde";
                ChkFiltroFecha.Checked = false;
                DtpFechaMin.Enabled = true;
                DtpFechaMax.Enabled = true;
            }
            else
            {
                DtpFechaMin.Enabled = false;
                DtpFechaMax.Enabled = false;
            }
        }
    }
}
