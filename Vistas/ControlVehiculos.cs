using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlVehiculos : UserControl, IVehiculosVista
    {
        private List<Vehiculo> _vehiculosOriginales = new();
        private List<Taxista> _listaConductores = new();
        private bool _cargando = false;

        public ControlVehiculos()
        {
            InitializeComponent();
            this.Load += Control_Load;
        }

        public int IdSeleccionado { get; set; } = 0;
        public string NumeroEconomicoText { get => txtNumeroEconomico.Text.Trim(); set => txtNumeroEconomico.Text = value; }
        public string PlacaText { get => txtPlaca.Text.Trim(); set => txtPlaca.Text = value; }
        public string MarcaText { get => txtMarca.Text.Trim(); set => txtMarca.Text = value; }
        public string ModeloText { get => txtModelo.Text.Trim(); set => txtModelo.Text = value; }
        public int AnioValue { get => (int)numAnio.Value; set => numAnio.Value = value; }
        public string NumeroSerieText { get => txtNumeroSerie.Text.Trim(); set => txtNumeroSerie.Text = value; }
        public string ColorText { get => txtColor.Text.Trim(); set => txtColor.Text = value; }
        public string PropietarioText { get => txtPropietario.Text.Trim(); set => txtPropietario.Text = value; }
        public string ConductorAsignadoText
        {
            get => cmbConductorAsignado.SelectedItem is Taxista t ? t.NombreCompleto : "";
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    var match = _listaConductores.Find(t => t.NombreCompleto == value || t.Nombre == value);
                    if (match != null)
                        cmbConductorAsignado.SelectedItem = match;
                    else
                        cmbConductorAsignado.Text = value;
                }
                else if (cmbConductorAsignado.Items.Count > 0)
                    cmbConductorAsignado.SelectedIndex = -1;
            }
        }
        public string EstadoValue { get => cmbEstado.Text; set => cmbEstado.Text = value; }

        private bool _esModoEdicion = false;
        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                btnCancelar.Visible = value;
                lblFormTitulo.Text = value ? "EDITAR UNIDAD" : "NUEVA UNIDAD";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
            }
        }

        public event EventHandler? AlGuardar;
        public event EventHandler? AlNuevo;
        public event EventHandler? AlCancelarEdicion;

        private void Control_Load(object? sender, EventArgs e)
        {
            btnNuevo.Click += (s, e) => AlNuevo?.Invoke(this, EventArgs.Empty);
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
        }

        public void CargarVehiculos(List<Vehiculo> vehiculos)
        {
            _vehiculosOriginales = vehiculos;
            AplicarFiltro();
        }

        public void CargarConductores(List<Taxista> conductores)
        {
            _listaConductores = conductores;
            cmbConductorAsignado.DataSource = null;
            cmbConductorAsignado.DisplayMember = "NombreCompleto";
            cmbConductorAsignado.ValueMember = "Id";
            cmbConductorAsignado.DataSource = new List<Taxista>(conductores);
            cmbConductorAsignado.SelectedIndex = -1;
        }

        private void AplicarFiltro()
        {
            _cargando = true;
            string filtro = txtBuscar.Text.Trim().ToLower();
            if (filtro == "" || filtro == "buscar por número económico o placas...")
            {
                dgvVehiculos.DataSource = null;
                dgvVehiculos.DataSource = _vehiculosOriginales;
            }
            else
            {
                var filtrados = _vehiculosOriginales
                    .Where(v => v.NumeroEconomico.ToLower().Contains(filtro)
                             || v.Placa.ToLower().Contains(filtro))
                    .ToList();
                dgvVehiculos.DataSource = null;
                dgvVehiculos.DataSource = filtrados;
            }
            ConfigurarColumnas();
            _cargando = false;
        }

        private void ConfigurarColumnas()
        {
            if (dgvVehiculos.Columns["Id"] != null) dgvVehiculos.Columns["Id"].Visible = false;
            if (dgvVehiculos.Columns["NumeroEconomico"] != null) dgvVehiculos.Columns["NumeroEconomico"].HeaderText = "Nº Económico";
            if (dgvVehiculos.Columns["Placa"] != null) dgvVehiculos.Columns["Placa"].HeaderText = "Placas";
            if (dgvVehiculos.Columns["Marca"] != null) dgvVehiculos.Columns["Marca"].HeaderText = "Marca";
            if (dgvVehiculos.Columns["Modelo"] != null) dgvVehiculos.Columns["Modelo"].HeaderText = "Modelo";
            if (dgvVehiculos.Columns["Anio"] != null) dgvVehiculos.Columns["Anio"].HeaderText = "Año";
            if (dgvVehiculos.Columns["Color"] != null) { dgvVehiculos.Columns["Color"].HeaderText = "Color"; dgvVehiculos.Columns["Color"].Width = 70; }
            if (dgvVehiculos.Columns["NumeroSerie"] != null) dgvVehiculos.Columns["NumeroSerie"].HeaderText = "Nº Serie";
            if (dgvVehiculos.Columns["CapacidadPasajeros"] != null) dgvVehiculos.Columns["CapacidadPasajeros"].Visible = false;
            if (dgvVehiculos.Columns["TipoCombustible"] != null) dgvVehiculos.Columns["TipoCombustible"].Visible = false;
            if (dgvVehiculos.Columns["TarjetaCirculacion"] != null) dgvVehiculos.Columns["TarjetaCirculacion"].Visible = false;
            if (dgvVehiculos.Columns["Estado"] != null) dgvVehiculos.Columns["Estado"].HeaderText = "Estado";
            if (dgvVehiculos.Columns["EstadoTexto"] != null) dgvVehiculos.Columns["EstadoTexto"].Visible = false;
            if (dgvVehiculos.Columns["Propietario"] != null) { dgvVehiculos.Columns["Propietario"].HeaderText = "Propietario"; dgvVehiculos.Columns["Propietario"].Width = 120; }
            if (dgvVehiculos.Columns["ConductorAsignado"] != null) { dgvVehiculos.Columns["ConductorAsignado"].HeaderText = "Conductor"; dgvVehiculos.Columns["ConductorAsignado"].Width = 120; }
            if (dgvVehiculos.Columns["Descripcion"] != null) dgvVehiculos.Columns["Descripcion"].Visible = false;

            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Unidades", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            NumeroEconomicoText = "";
            PlacaText = "";
            MarcaText = "";
            ModeloText = "";
            AnioValue = DateTime.Now.Year;
            NumeroSerieText = "";
            ColorText = "";
            PropietarioText = "";
            if (cmbConductorAsignado.Items.Count > 0) cmbConductorAsignado.SelectedIndex = -1;
            EstadoValue = "Disponible";
            EsModoEdicion = false;
        }

        public Vehiculo? ObtenerSeleccionado()
        {
            if (dgvVehiculos.SelectedRows.Count > 0)
                return dgvVehiculos.SelectedRows[0].DataBoundItem as Vehiculo;
            return null;
        }

        private void TxtBuscar_Enter(object? sender, EventArgs e)
        {
            if (txtBuscar.Text == "Buscar por número económico o placas...")
            {
                txtBuscar.Text = "";
                txtBuscar.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void TxtBuscar_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = "Buscar por número económico o placas...";
                txtBuscar.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void TxtBuscar_TextChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
                AplicarFiltro();
        }

        private void DgvVehiculos_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                var v = ObtenerSeleccionado();
                if (v != null)
                {
                    EsModoEdicion = true;
                    IdSeleccionado = v.Id;
                    NumeroEconomicoText = v.NumeroEconomico;
                    PlacaText = v.Placa;
                    MarcaText = v.Marca;
                    ModeloText = v.Modelo;
                    AnioValue = v.Anio;
                    NumeroSerieText = v.NumeroSerie ?? "";
                    ColorText = v.Color ?? "";
                    PropietarioText = v.Propietario ?? "";
                    ConductorAsignadoText = v.ConductorAsignado ?? "";
                    EstadoValue = v.Estado;
                }
            }
        }

        private void DgvVehiculos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_cargando || e.RowIndex < 0) return;
            var v = dgvVehiculos.Rows[e.RowIndex].DataBoundItem as Vehiculo;
            if (v != null)
            {
                EsModoEdicion = true;
            }
        }

        public void ModoSoloConsulta()
        {
            panelForm.Enabled = false;
            btnNuevo.Visible = false;
            btnGuardar.Visible = false;
        }
    }
}
