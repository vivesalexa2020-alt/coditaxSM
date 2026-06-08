using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlHistorial : UserControl, IHistorialVista
    {
        private List<Viaje> _viajes = new();

        public ControlHistorial()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AlCargar?.Invoke(this, EventArgs.Empty);
        }

        public string TextoBusqueda => txtBuscar.Text.Trim();
        public DateTime FechaDesde { get => dtpFechaDesde.Value; set => dtpFechaDesde.Value = value; }
        public DateTime FechaHasta { get => dtpFechaHasta.Value; set => dtpFechaHasta.Value = value; }
        public string FiltroEstado
        {
            get
            {
                int idx = cmbEstado.SelectedIndex;
                return idx <= 0 ? "" : (cmbEstado.SelectedItem?.ToString() ?? "");
            }
        }

        public event EventHandler? AlCargar;
        public event EventHandler? AlBuscar;
        public event EventHandler? AlVerDetalle;

        private void ConfigurarEventos()
        {
            btnBuscar.Click += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) AlBuscar?.Invoke(this, EventArgs.Empty);
            };
            dtpFechaDesde.ValueChanged += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
            dtpFechaHasta.ValueChanged += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
            cmbEstado.SelectedIndexChanged += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
            dgvHistorial.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) AlVerDetalle?.Invoke(this, EventArgs.Empty);
            };
            dgvHistorial.CellFormatting += DgvHistorial_CellFormatting;
        }

        private void DgvHistorial_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null) return;

            if (dgvHistorial.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                string estado = e.Value.ToString() ?? "";
                e.Value = estado switch
                {
                    "Completado" => "✔ Completado",
                    "Cancelado" => "✘ Cancelado",
                    "En Curso" => "▶ En Curso",
                    "Programado" => "○ Programado",
                    _ => estado
                };
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.ForeColor = estado switch
                {
                    "Completado" => Color.FromArgb(16, 185, 129),
                    "Cancelado" => Color.FromArgb(239, 68, 68),
                    "En Curso" => Color.FromArgb(59, 130, 246),
                    "Programado" => Color.FromArgb(100, 116, 139),
                    _ => Color.FromArgb(30, 41, 59)
                };
            }

            if (dgvHistorial.Columns[e.ColumnIndex].Name == "HoraSalida" && e.Value != null)
                e.Value = ((TimeSpan)e.Value).ToString(@"hh\:mm");
            if (dgvHistorial.Columns[e.ColumnIndex].Name == "HoraLlegada" && e.Value != null)
                e.Value = ((TimeSpan)e.Value).ToString(@"hh\:mm");
        }

        public void CargarViajes(List<Viaje> viajes)
        {
            _viajes = viajes;
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = viajes;

            if (dgvHistorial.Columns["Id"] != null) dgvHistorial.Columns["Id"].Visible = false;
            if (dgvHistorial.Columns["TaxistaId"] != null) dgvHistorial.Columns["TaxistaId"].Visible = false;
            if (dgvHistorial.Columns["VehiculoId"] != null) dgvHistorial.Columns["VehiculoId"].Visible = false;
            if (dgvHistorial.Columns["OperadorId"] != null) dgvHistorial.Columns["OperadorId"].Visible = false;
            if (dgvHistorial.Columns["Pasajeros"] != null) dgvHistorial.Columns["Pasajeros"].Visible = false;
            if (dgvHistorial.Columns["FechaHoraProgramada"] != null) dgvHistorial.Columns["FechaHoraProgramada"].Visible = false;

            if (dgvHistorial.Columns["Folio"] != null) dgvHistorial.Columns["Folio"].HeaderText = "Folio";
            if (dgvHistorial.Columns["FechaCreacion"] != null) { dgvHistorial.Columns["FechaCreacion"].HeaderText = "Creado"; dgvHistorial.Columns["FechaCreacion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"; }
            if (dgvHistorial.Columns["FechaProgramada"] != null) { dgvHistorial.Columns["FechaProgramada"].HeaderText = "Fecha"; dgvHistorial.Columns["FechaProgramada"].DefaultCellStyle.Format = "dd/MM/yyyy"; }
            if (dgvHistorial.Columns["HoraProgramada"] != null) { dgvHistorial.Columns["HoraProgramada"].HeaderText = "Hora prog."; dgvHistorial.Columns["HoraProgramada"].DefaultCellStyle.Format = @"hh\:mm"; }
            if (dgvHistorial.Columns["HoraSalida"] != null) { dgvHistorial.Columns["HoraSalida"].HeaderText = "Salida"; dgvHistorial.Columns["HoraSalida"].DefaultCellStyle.Format = @"hh\:mm"; }
            if (dgvHistorial.Columns["HoraLlegada"] != null) { dgvHistorial.Columns["HoraLlegada"].HeaderText = "Llegada"; dgvHistorial.Columns["HoraLlegada"].DefaultCellStyle.Format = @"hh\:mm"; }
            if (dgvHistorial.Columns["NombreTaxista"] != null) dgvHistorial.Columns["NombreTaxista"].HeaderText = "Taxista";
            if (dgvHistorial.Columns["PlacaVehiculo"] != null) dgvHistorial.Columns["PlacaVehiculo"].HeaderText = "Vehículo";
            if (dgvHistorial.Columns["RutaDestinoFinal"] != null) dgvHistorial.Columns["RutaDestinoFinal"].HeaderText = "Ruta";
            if (dgvHistorial.Columns["Tarifa"] != null) { dgvHistorial.Columns["Tarifa"].HeaderText = "Tarifa ($)"; dgvHistorial.Columns["Tarifa"].DefaultCellStyle.Format = "N2"; }
            if (dgvHistorial.Columns["Estado"] != null) dgvHistorial.Columns["Estado"].HeaderText = "Estado";
            if (dgvHistorial.Columns["TotalPasajeros"] != null) dgvHistorial.Columns["TotalPasajeros"].HeaderText = "Pasaj.";
            if (dgvHistorial.Columns["TotalIngresos"] != null) { dgvHistorial.Columns["TotalIngresos"].HeaderText = "Ingresos ($)"; dgvHistorial.Columns["TotalIngresos"].DefaultCellStyle.Format = "N2"; }
            if (dgvHistorial.Columns["NombreOperador"] != null) dgvHistorial.Columns["NombreOperador"].HeaderText = "Operador";
            if (dgvHistorial.Columns["ObservacionesGenerales"] != null) dgvHistorial.Columns["ObservacionesGenerales"].HeaderText = "Observaciones";

            int total = viajes.Count;
            int completados = viajes.Count(v => v.Estado == "Completado");
            int cancelados = viajes.Count(v => v.Estado == "Cancelado");
            decimal ingresos = viajes.Sum(v => v.TotalIngresos);

            lblTotal.Text = $"Total: {total} viajes";
            lblCompletados.Text = $"✔ Completados: {completados}";
            lblCancelados.Text = $"✘ Cancelados: {cancelados}";
            lblIngresos.Text = $"💰 Ingresos: ${ingresos:N2}";
        }

        public Viaje? ObtenerSeleccionado()
        {
            if (dgvHistorial.SelectedRows.Count > 0)
                return dgvHistorial.SelectedRows[0].DataBoundItem as Viaje;
            return null;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, esError ? "Error" : "Historial",
                MessageBoxButtons.OK, esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}
