using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlReportes : UserControl, IReportesVista
    {
        private List<Viaje> _viajesActuales = new();

        public ControlReportes()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        public DateTime FechaInicioValue { get => dtpInicio.Value; set => dtpInicio.Value = value; }
        public DateTime FechaFinValue { get => dtpFin.Value; set => dtpFin.Value = value; }

        public int? TaxistaSeleccionadoId
        {
            get
            {
                if (cmbTaxistas.SelectedValue is int id && id > 0) return id;
                return null;
            }
        }

        public int? OperadorSeleccionadoId
        {
            get
            {
                if (cmbOperadores.SelectedValue is int id && id > 0) return id;
                return null;
            }
        }

        public int TotalViajes { set => lblTotalViajesValor.Text = value.ToString(); }
        public decimal MontoTotal { set => lblMontoTotalValor.Text = $"${value:N2}"; }
        public int Cancelaciones { set => lblCancelacionesValor.Text = value.ToString(); }
        public decimal Comisiones { set => lblComisionesValor.Text = $"${value:N2}"; }

        public List<Viaje> ViajesActuales => _viajesActuales;

        public event EventHandler? AlBuscarReportes;
        public event EventHandler? AlLimpiarFiltros;
        public event EventHandler? AlGenerarPDF;

        private void ConfigurarEventos()
        {
            btnBuscar.Click += (s, e) => AlBuscarReportes?.Invoke(this, EventArgs.Empty);
            btnLimpiar.Click += (s, e) => AlLimpiarFiltros?.Invoke(this, EventArgs.Empty);
            btnGenerarPDF.Click += (s, e) => AlGenerarPDF?.Invoke(this, EventArgs.Empty);
        }

        public void CargarFiltros(List<Taxista> taxistas, List<Usuario> operadores)
        {
            var listaTaxistas = new List<Taxista>
            {
                new Taxista { Id = -1, Nombre = "[Todos los Choferes]" }
            };
            listaTaxistas.AddRange(taxistas);
            cmbTaxistas.DataSource = null;
            cmbTaxistas.DisplayMember = "Nombre";
            cmbTaxistas.ValueMember = "Id";
            cmbTaxistas.DataSource = listaTaxistas;
            cmbTaxistas.SelectedIndex = 0;

            var listaOperadores = new List<Usuario>
            {
                new Usuario { Id = -1, NombreCompleto = "[Todos los Operadores]" }
            };
            listaOperadores.AddRange(operadores);
            cmbOperadores.DataSource = null;
            cmbOperadores.DisplayMember = "NombreCompleto";
            cmbOperadores.ValueMember = "Id";
            cmbOperadores.DataSource = listaOperadores;
            cmbOperadores.SelectedIndex = 0;
        }

        public void CargarViajes(List<Viaje> viajes)
        {
            _viajesActuales = viajes;

            dgvViajes.DataSource = null;
            dgvViajes.DataSource = viajes;

            var ocultar = new[] {
                "Id", "TaxistaId", "VehiculoId", "FechaCreacion",
                "HoraProgramada", "Pasajeros", "FechaHoraProgramada",
                "OperadorId", "ObservacionesGenerales"
            };
            foreach (var col in ocultar)
                if (dgvViajes.Columns[col] != null)
                    dgvViajes.Columns[col].Visible = false;

            if (dgvViajes.Columns["Folio"] != null)
                dgvViajes.Columns["Folio"].HeaderText = "Folio";
            if (dgvViajes.Columns["FechaProgramada"] != null)
            {
                dgvViajes.Columns["FechaProgramada"].HeaderText = "Fecha";
                dgvViajes.Columns["FechaProgramada"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvViajes.Columns["NombreTaxista"] != null)
                dgvViajes.Columns["NombreTaxista"].HeaderText = "Chofer";
            if (dgvViajes.Columns["PlacaVehiculo"] != null)
                dgvViajes.Columns["PlacaVehiculo"].HeaderText = "Unidad";
            if (dgvViajes.Columns["RutaDestinoFinal"] != null)
                dgvViajes.Columns["RutaDestinoFinal"].HeaderText = "Ruta Destino";
            if (dgvViajes.Columns["TotalPasajeros"] != null)
                dgvViajes.Columns["TotalPasajeros"].HeaderText = "Pax";
            if (dgvViajes.Columns["TotalIngresos"] != null)
            {
                dgvViajes.Columns["TotalIngresos"].HeaderText = "Ingresos ($)";
                dgvViajes.Columns["TotalIngresos"].DefaultCellStyle.Format = "N2";
            }
            if (dgvViajes.Columns["Tarifa"] != null)
            {
                dgvViajes.Columns["Tarifa"].HeaderText = "Tarifa ($)";
                dgvViajes.Columns["Tarifa"].DefaultCellStyle.Format = "N2";
            }
            if (dgvViajes.Columns["Estado"] != null)
                dgvViajes.Columns["Estado"].HeaderText = "Estado";
            if (dgvViajes.Columns["NombreOperador"] != null)
                dgvViajes.Columns["NombreOperador"].HeaderText = "Operador";

            dgvViajes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            for (int i = 0; i < dgvViajes.Rows.Count; i++)
            {
                var estado = dgvViajes.Rows[i].Cells["Estado"].Value?.ToString();
                dgvViajes.Rows[i].DefaultCellStyle.BackColor = estado switch
                {
                    "Completado" => System.Drawing.Color.FromArgb(220, 252, 231),
                    "Cancelado" => System.Drawing.Color.FromArgb(254, 226, 226),
                    "En Curso" => System.Drawing.Color.FromArgb(219, 234, 254),
                    "Programado" => System.Drawing.Color.FromArgb(254, 249, 195),
                    _ => System.Drawing.Color.White
                };
                dgvViajes.Rows[i].DefaultCellStyle.ForeColor = estado switch
                {
                    "Completado" => System.Drawing.Color.FromArgb(22, 101, 52),
                    "Cancelado" => System.Drawing.Color.FromArgb(153, 27, 27),
                    "En Curso" => System.Drawing.Color.FromArgb(30, 58, 138),
                    "Programado" => System.Drawing.Color.FromArgb(133, 77, 14),
                    _ => System.Drawing.Color.Black
                };
            }
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Reportes y Finanzas", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}
