using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlCierreTurno : UserControl, ICierreTurnoVista
    {
        public ControlCierreTurno()
        {
            InitializeComponent();
            ConfigurarEventos();
            ConfigurarGrillaViajes();
        }

        public event EventHandler? AlCerrarTurno;
        public event EventHandler? AlActualizar;
        public event EventHandler? AlFiltrarHistorial;
        public event EventHandler? AlExportarHistorial;

        private void ConfigurarEventos()
        {
            btnCerrarTurno.Click += (s, e) => AlCerrarTurno?.Invoke(this, EventArgs.Empty);
            btnActualizar.Click += (s, e) => AlActualizar?.Invoke(this, EventArgs.Empty);
            btnFiltrarHistorial.Click += (s, e) => AlFiltrarHistorial?.Invoke(this, EventArgs.Empty);
            btnExportarHistorial.Click += (s, e) => AlExportarHistorial?.Invoke(this, EventArgs.Empty);

            btnCerrarTurno.MouseEnter += (s, e) => btnCerrarTurno.BackColor = Color.FromArgb(100, 5, 25);
            btnCerrarTurno.MouseLeave += (s, e) => btnCerrarTurno.BackColor = Color.FromArgb(130, 10, 35);
            btnActualizar.MouseEnter += (s, e) => btnActualizar.BackColor = Color.FromArgb(37, 99, 235);
            btnActualizar.MouseLeave += (s, e) => btnActualizar.BackColor = Color.FromArgb(59, 130, 246);
            btnFiltrarHistorial.MouseEnter += (s, e) => btnFiltrarHistorial.BackColor = Color.FromArgb(37, 99, 235);
            btnFiltrarHistorial.MouseLeave += (s, e) => btnFiltrarHistorial.BackColor = Color.FromArgb(59, 130, 246);
            btnExportarHistorial.MouseEnter += (s, e) => btnExportarHistorial.BackColor = Color.FromArgb(5, 150, 105);
            btnExportarHistorial.MouseLeave += (s, e) => btnExportarHistorial.BackColor = Color.FromArgb(16, 185, 129);
        }

        private void ConfigurarGrillaViajes()
        {
            dgvViajes.Columns.Add("colFolio", "Folio");
            dgvViajes.Columns.Add("colHora", "Hora");
            dgvViajes.Columns.Add("colTaxista", "Chofer");
            dgvViajes.Columns.Add("colUnidad", "Unidad");
            dgvViajes.Columns.Add("colRuta", "Destino");
            dgvViajes.Columns.Add("colPax", "Pasajeros");
            dgvViajes.Columns.Add("colIngresos", "Ingresos $");
            dgvViajes.Columns.Add("colEstado", "Estado");

            dgvViajes.Columns["colFolio"].Width = 100;
            dgvViajes.Columns["colHora"].Width = 50;
            dgvViajes.Columns["colTaxista"].Width = 120;
            dgvViajes.Columns["colUnidad"].Width = 70;
            dgvViajes.Columns["colRuta"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvViajes.Columns["colPax"].Width = 65;
            dgvViajes.Columns["colIngresos"].Width = 75;
            dgvViajes.Columns["colEstado"].Width = 80;
        }

        public void MostrarResumen(int viajesAsignados, int viajesCompletados, int viajesCancelados,
                                   int viajesPendientes, int totalPasajeros, decimal totalIngresos,
                                   int paquetesRegistrados, int paquetesEntregados,
                                   string fechaTurno)
        {
            lblFechaTurno.Text = $"Turno del: {fechaTurno}";
            lblTotalViajes.Text = viajesAsignados.ToString();
            lblTotalPasajeros.Text = totalPasajeros.ToString();
            lblTotalIngresos.Text = $"${totalIngresos:N2}";
            lblPendientes.Text = viajesPendientes.ToString();
            lblTotalCompletados.Text = viajesCompletados.ToString();
            lblTotalCancelados.Text = viajesCancelados.ToString();
            lblTotalPaquetes.Text = $"{paquetesRegistrados} / {paquetesEntregados}";

            if (viajesPendientes > 0)
            {
                lblAlertaPendientes.Text = $"{viajesPendientes} viaje(s) aun no completados";
                lblAlertaPendientes.Visible = true;
                btnCerrarTurno.Text = $"COMPLETAR Y CERRAR TURNO ({viajesPendientes} pendientes)";
            }
            else
            {
                lblAlertaPendientes.Text = "Todos los viajes estan completados";
                lblAlertaPendientes.Visible = true;
                btnCerrarTurno.Text = "CERRAR TURNO";
            }
        }

        public void CargarViajesTurno(List<Viaje> viajes)
        {
            dgvViajes.Rows.Clear();
            foreach (var v in viajes)
            {
                int i = dgvViajes.Rows.Add();
                dgvViajes.Rows[i].Cells["colFolio"].Value = v.Folio;
                dgvViajes.Rows[i].Cells["colHora"].Value = v.FechaHoraProgramada.ToString("HH:mm");
                dgvViajes.Rows[i].Cells["colTaxista"].Value = v.NombreTaxista;
                dgvViajes.Rows[i].Cells["colUnidad"].Value = v.PlacaVehiculo;
                dgvViajes.Rows[i].Cells["colRuta"].Value = v.RutaDestinoFinal;
                dgvViajes.Rows[i].Cells["colPax"].Value = v.TotalPasajeros;
                dgvViajes.Rows[i].Cells["colIngresos"].Value = $"${v.TotalIngresos:N2}";
                dgvViajes.Rows[i].Cells["colEstado"].Value = v.Estado;

                dgvViajes.Rows[i].DefaultCellStyle.BackColor = v.Estado switch
                {
                    "Completado" => Color.FromArgb(220, 252, 231),
                    "Cancelado" => Color.FromArgb(254, 226, 226),
                    "En Curso" => Color.FromArgb(219, 234, 254),
                    _ => Color.FromArgb(254, 249, 195)
                };
                dgvViajes.Rows[i].DefaultCellStyle.ForeColor = v.Estado switch
                {
                    "Completado" => Color.FromArgb(22, 101, 52),
                    "Cancelado" => Color.FromArgb(153, 27, 27),
                    "En Curso" => Color.FromArgb(30, 58, 138),
                    _ => Color.FromArgb(133, 77, 14)
                };
            }
        }

        public void MostrarInfoTurno(string operador, DateTime inicio, DateTime? fin, bool activo, double horasTrabajadas)
        {
            string cierre = fin.HasValue ? fin.Value.ToString("HH:mm") : "---";
            string estado = activo ? "ACTIVO" : "CERRADO";
            lblInfoTurno.Text = $"{estado}  |  Operador: {operador}  |  Inicio: {inicio:HH:mm}  |  Cierre: {cierre}  |  Horas: {horasTrabajadas:F1} h";
        }

        public void MostrarPanelOperador(bool visible)
        {
            panelInfoTurno.Visible = visible;
            panelTarjetas.Visible = visible;
            panelPendientes.Visible = visible;
            panelGrid.Visible = visible;
            panelAcciones.Visible = visible;
        }

        public void MostrarPanelAdmin(bool visible)
        {
            panelHistorialAdmin.Visible = visible;
            panelInfoTurno.Visible = !visible;
            panelTarjetas.Visible = !visible;
            panelPendientes.Visible = !visible;
            panelGrid.Visible = !visible;
            panelAcciones.Visible = !visible;
        }

        public void CargarHistorialTurnos(List<Turno> turnos)
        {
            dgvHistorialTurnos.Rows.Clear();
            foreach (var t in turnos)
            {
                int i = dgvHistorialTurnos.Rows.Add();
                dgvHistorialTurnos.Rows[i].Cells["colOpNombre"].Value = t.NombreOperador;
                dgvHistorialTurnos.Rows[i].Cells["colInicio"].Value = t.FechaInicio.ToString("dd/MM/yyyy HH:mm");
                dgvHistorialTurnos.Rows[i].Cells["colFin"].Value = t.FechaFin?.ToString("dd/MM/yyyy HH:mm") ?? "--";
                dgvHistorialTurnos.Rows[i].Cells["colDuracion"].Value = t.FechaFin.HasValue
                    ? $"{(t.FechaFin.Value - t.FechaInicio).TotalHours:F1}h"
                    : "En curso";
                dgvHistorialTurnos.Rows[i].Cells["colEstadoTurno"].Value = t.Activo ? "Activo" : "Cerrado";
                dgvHistorialTurnos.Rows[i].Cells["colUnidades"].Value = $"{t.TotalUnidades} unidad(es)";
                dgvHistorialTurnos.Rows[i].Cells["colIngresos"].Value = $"${t.TotalIngresos:N2}";
                dgvHistorialTurnos.Rows[i].Cells["colViajes"].Value = t.TotalViajes;
                dgvHistorialTurnos.Rows[i].Cells["colPasajeros"].Value = t.TotalPasajeros;
                dgvHistorialTurnos.Rows[i].Cells["colPaquetes"].Value = t.TotalPaquetes;
            }
        }

        public void CargarSelectorOperadores(List<Usuario> operadores)
        {
            var lista = new List<Usuario> { new Usuario { Id = -1, NombreCompleto = "[Todos los Operadores]" } };
            lista.AddRange(operadores);
            cmbFiltroOperadorHist.DataSource = null;
            cmbFiltroOperadorHist.DisplayMember = "NombreCompleto";
            cmbFiltroOperadorHist.ValueMember = "Id";
            cmbFiltroOperadorHist.DataSource = lista;
            cmbFiltroOperadorHist.SelectedIndex = 0;
        }

        public int? OperadorFiltroHistorial =>
            cmbFiltroOperadorHist.SelectedValue is int id && id > 0 ? id : null;

        public DateTime FechaDesdeHistorial => dtpHistDesde.Value;
        public DateTime FechaHastaHistorial => dtpHistHasta.Value;

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Cierre de Turno", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}
