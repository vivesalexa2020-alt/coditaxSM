using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlPaqueteria : UserControl, IPaqueteriaVista
    {
        private bool _esModoEdicion;

        public ControlPaqueteria()
        {
            InitializeComponent();
            ConfigurarEventos();
            LimpiarCampos();
        }

        public int IdSeleccionado { get; set; }
        public string RemitenteText { get => txtRemitente.Text.Trim(); set => txtRemitente.Text = value; }
        public string DestinatarioText { get => txtDestinatario.Text.Trim(); set => txtDestinatario.Text = value; }
        public string TelefonoText { get => txtTelefono.Text.Trim(); set => txtTelefono.Text = value; }
        public string DireccionOrigenText { get => txtDireccionOrigen.Text.Trim(); set => txtDireccionOrigen.Text = value; }
        public string DireccionDestinoText { get => txtDireccionDestino.Text.Trim(); set => txtDireccionDestino.Text = value; }
        public string DescripcionText { get => txtDescripcion.Text.Trim(); set => txtDescripcion.Text = value; }
        public decimal PesoValue { get => numPeso.Value; set => numPeso.Value = value; }
        public decimal PrecioValue { get => numPrecio.Value; set => numPrecio.Value = value; }
        public DateTime FechaValue { get => dtpFecha.Value; set => dtpFecha.Value = value; }
        public string EstadoSeleccionado
        {
            get => cmbEstado.SelectedItem?.ToString() ?? "Pendiente";
            set { if (cmbEstado.Items.Contains(value)) cmbEstado.SelectedItem = value; }
        }
        public string TextoBusqueda => txtBuscar.Text.Trim();

        public int TaxistaSeleccionadoId =>
            cmbTaxista.SelectedValue is int id ? id : 0;

        public int VehiculoSeleccionadoId =>
            cmbVehiculo.SelectedValue is int id ? id : 0;

        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                lblFormTitulo.Text = value ? "EDITAR PAQUETE" : "REGISTRAR PAQUETE";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
                btnCancelar.Visible = value;
            }
        }

        public event EventHandler? AlGuardar;
        public event EventHandler? AlModificarSeleccionado;
        public event EventHandler? AlEliminarSeleccionado;
        public event EventHandler? AlCancelarEdicion;
        public event EventHandler? AlBuscar;

        private void ConfigurarEventos()
        {
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnEliminar.Click += (s, e) => AlEliminarSeleccionado?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
            txtBuscar.TextChanged += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
            txtTelefono.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            dgvPaquetes.SelectionChanged += (s, e) =>
            {
                var p = ObtenerSeleccionado();
                if (p != null)
                {
                    IdSeleccionado = p.Id;
                    RemitenteText = p.Remitente;
                    DestinatarioText = p.Destinatario;
                    TelefonoText = p.TelefonoDestinatario ?? "";
                    DireccionOrigenText = p.DireccionOrigen ?? "";
                    DireccionDestinoText = p.DireccionDestino ?? "";
                    DescripcionText = p.Descripcion ?? "";
                    PesoValue = p.Peso;
                    PrecioValue = p.Precio;
                    FechaValue = p.FechaEnvio;
                    EstadoSeleccionado = p.Estado;
                    cmbTaxista.SelectedValue = p.TaxistaId;
                    cmbVehiculo.SelectedValue = p.VehiculoId;
                    EsModoEdicion = true;
                }
            };
            dgvPaquetes.CellDoubleClick += (s, e) => AlModificarSeleccionado?.Invoke(this, EventArgs.Empty);
        }

        public void CargarSelectores(List<Taxista> taxistas, List<Vehiculo> vehiculos)
        {
            cmbTaxista.DataSource = null;
            cmbTaxista.DisplayMember = "Nombre";
            cmbTaxista.ValueMember = "Id";
            cmbTaxista.DataSource = taxistas;

            cmbVehiculo.DataSource = null;
            cmbVehiculo.DisplayMember = "Descripcion";
            cmbVehiculo.ValueMember = "Id";
            cmbVehiculo.DataSource = vehiculos;
        }

        public void CargarPaquetes(List<Paquete> paquetes)
        {
            dgvPaquetes.DataSource = null;
            dgvPaquetes.DataSource = paquetes;

            if (dgvPaquetes.Columns["Id"] != null) dgvPaquetes.Columns["Id"].Visible = false;
            if (dgvPaquetes.Columns["Remitente"] != null) dgvPaquetes.Columns["Remitente"].HeaderText = "Remitente";
            if (dgvPaquetes.Columns["Destinatario"] != null) dgvPaquetes.Columns["Destinatario"].HeaderText = "Destinatario";
            if (dgvPaquetes.Columns["TelefonoDestinatario"] != null) dgvPaquetes.Columns["TelefonoDestinatario"].HeaderText = "Teléfono";
            if (dgvPaquetes.Columns["DireccionOrigen"] != null) dgvPaquetes.Columns["DireccionOrigen"].HeaderText = "Dirección origen";
            if (dgvPaquetes.Columns["DireccionDestino"] != null) dgvPaquetes.Columns["DireccionDestino"].HeaderText = "Dirección destino";
            if (dgvPaquetes.Columns["Descripcion"] != null) dgvPaquetes.Columns["Descripcion"].HeaderText = "Descripción";
            if (dgvPaquetes.Columns["Peso"] != null) { dgvPaquetes.Columns["Peso"].HeaderText = "Peso (kg)"; dgvPaquetes.Columns["Peso"].DefaultCellStyle.Format = "N2"; }
            if (dgvPaquetes.Columns["Precio"] != null) { dgvPaquetes.Columns["Precio"].HeaderText = "Precio ($)"; dgvPaquetes.Columns["Precio"].DefaultCellStyle.Format = "N2"; }
            if (dgvPaquetes.Columns["FechaEnvio"] != null) { dgvPaquetes.Columns["FechaEnvio"].HeaderText = "Fecha envío"; dgvPaquetes.Columns["FechaEnvio"].DefaultCellStyle.Format = "dd/MM/yyyy"; }
            if (dgvPaquetes.Columns["Estado"] != null) dgvPaquetes.Columns["Estado"].HeaderText = "Estado";
            if (dgvPaquetes.Columns["NombreTaxista"] != null) { dgvPaquetes.Columns["NombreTaxista"].HeaderText = "Chofer"; dgvPaquetes.Columns["NombreTaxista"].Width = 120; }
            if (dgvPaquetes.Columns["DescripcionVehiculo"] != null) { dgvPaquetes.Columns["DescripcionVehiculo"].HeaderText = "Unidad"; dgvPaquetes.Columns["DescripcionVehiculo"].Width = 120; }
            if (dgvPaquetes.Columns["TaxistaId"] != null) dgvPaquetes.Columns["TaxistaId"].Visible = false;
            if (dgvPaquetes.Columns["VehiculoId"] != null) dgvPaquetes.Columns["VehiculoId"].Visible = false;

            dgvPaquetes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblTotal.Text = $"Total paquetes: {paquetes.Count}";
        }

        public Paquete? ObtenerSeleccionado()
        {
            if (dgvPaquetes.SelectedRows.Count > 0)
                return dgvPaquetes.SelectedRows[0].DataBoundItem as Paquete;
            return null;
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            RemitenteText = "";
            DestinatarioText = "";
            TelefonoText = "";
            DireccionOrigenText = "";
            DireccionDestinoText = "";
            DescripcionText = "";
            PesoValue = 0;
            PrecioValue = 0;
            dtpFecha.Value = DateTime.Today;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            if (cmbTaxista.Items.Count > 0) cmbTaxista.SelectedIndex = 0;
            if (cmbVehiculo.Items.Count > 0) cmbVehiculo.SelectedIndex = 0;
            EsModoEdicion = false;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Paquetería", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}
