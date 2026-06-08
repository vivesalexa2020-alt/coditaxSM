using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlConfiguracion : UserControl, IConfiguracionVista
    {
        public ControlConfiguracion()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        public int IdSeleccionado { get; set; } = 0;
        public string OrigenText { get => txtOrigen.Text.Trim(); set => txtOrigen.Text = value; }
        public string DestinoText { get => txtDestino.Text.Trim(); set => txtDestino.Text = value; }
        public decimal PrecioValue { get => numPrecio.Value; set => numPrecio.Value = value; }
        public string EstadoSeleccionado
        {
            get => cmbEstado.SelectedItem?.ToString() ?? "Activo";
            set { if (cmbEstado.Items.Contains(value)) cmbEstado.SelectedItem = value; }
        }

        private bool _esModoEdicion = false;
        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                btnCancelar.Visible = value;
                lblFormTitulo.Text = value ? "EDITAR TARIFA" : "REGISTRAR TARIFA";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
            }
        }

        public string TextoBusqueda => txtBuscar.Text.Trim();

        public event EventHandler? AlGuardar;
        public event EventHandler? AlNuevo;
        public event EventHandler? AlModificarSeleccionado;
        public event EventHandler? AlEliminarSeleccionado;
        public event EventHandler? AlCancelarEdicion;
        public event EventHandler? AlBuscar;

        private void ConfigurarEventos()
        {
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
            btnNuevo.Click += (s, e) => AlNuevo?.Invoke(this, EventArgs.Empty);
            btnModificar.Click += (s, e) => AlModificarSeleccionado?.Invoke(this, EventArgs.Empty);
            btnEliminar.Click += (s, e) => AlEliminarSeleccionado?.Invoke(this, EventArgs.Empty);
            txtBuscar.TextChanged += (s, e) => AlBuscar?.Invoke(this, EventArgs.Empty);
        }

        public void CargarRutas(List<RutaPrecio> rutas)
        {
            dgvRutas.DataSource = null;
            dgvRutas.DataSource = rutas;

            if (dgvRutas.Columns["Id"] != null) dgvRutas.Columns["Id"].Visible = false;
            if (dgvRutas.Columns["NombreRuta"] != null) dgvRutas.Columns["NombreRuta"].Visible = false;
            if (dgvRutas.Columns["Origen"] != null) dgvRutas.Columns["Origen"].HeaderText = "Origen";
            if (dgvRutas.Columns["Destino"] != null) dgvRutas.Columns["Destino"].HeaderText = "Destino";
            if (dgvRutas.Columns["Precio"] != null)
            {
                dgvRutas.Columns["Precio"].HeaderText = "Precio ($)";
                dgvRutas.Columns["Precio"].DefaultCellStyle.Format = "N2";
            }
            if (dgvRutas.Columns["Estado"] != null) dgvRutas.Columns["Estado"].HeaderText = "Estado";

            dgvRutas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Configuración", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            OrigenText = "";
            DestinoText = "";
            PrecioValue = 0;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            EsModoEdicion = false;
        }

        public RutaPrecio? ObtenerSeleccionado()
        {
            if (dgvRutas.SelectedRows.Count > 0)
                return dgvRutas.SelectedRows[0].DataBoundItem as RutaPrecio;
            return null;
        }
    }
}
