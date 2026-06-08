using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlTaxistas : UserControl, ITaxistasVista
    {
        private List<Taxista> _taxistasOriginales = new();
        private string _directorioFotos = "";

        public ControlTaxistas()
        {
            InitializeComponent();
            _directorioFotos = Path.Combine(Application.StartupPath, "FotosChoferes");
            Directory.CreateDirectory(_directorioFotos);
            this.Load += Control_Load;
        }

        public int IdSeleccionado { get; set; } = 0;
        public string NombreText { get => txtNombre.Text.Trim(); set => txtNombre.Text = value; }
        public string ApellidosText { get => txtApellidos.Text.Trim(); set => txtApellidos.Text = value; }
        public string LicenciaText { get => txtLicencia.Text.Trim(); set => txtLicencia.Text = value; }
        public string TelefonoText { get => txtTelefono.Text.Trim(); set => txtTelefono.Text = value; }
        public string DireccionText { get => txtDireccion.Text.Trim(); set => txtDireccion.Text = value; }
        public string RFCText { get => txtRFC.Text.Trim().ToUpper(); set => txtRFC.Text = value; }
        public string NumeroEmergenciaText { get => txtNumeroEmergencia.Text.Trim(); set => txtNumeroEmergencia.Text = value; }

        public DateTime? FechaNacimientoValue
        {
            get => dtpFechaNacimiento.Checked ? dtpFechaNacimiento.Value : null;
            set
            {
                if (value.HasValue)
                {
                    dtpFechaNacimiento.Value = value.Value;
                    dtpFechaNacimiento.Checked = true;
                }
                else
                {
                    dtpFechaNacimiento.Checked = false;
                    dtpFechaNacimiento.Value = DateTime.Today.AddYears(-30);
                }
            }
        }

        public DateTime? FechaVencimientoLicenciaValue
        {
            get => dtpVencLicencia.Checked ? dtpVencLicencia.Value : null;
            set
            {
                if (value.HasValue)
                {
                    dtpVencLicencia.Value = value.Value;
                    dtpVencLicencia.Checked = true;
                }
                else
                {
                    dtpVencLicencia.Checked = false;
                    dtpVencLicencia.Value = DateTime.Today.AddYears(1);
                }
            }
        }

        public bool ActivoValue { get => chkActivo.Checked; set => chkActivo.Checked = value; }

        public string? RutaFoto
        {
            get => _rutaFoto;
            set
            {
                _rutaFoto = value;
                CargarImagen(_rutaFoto);
            }
        }
        private string? _rutaFoto;

        private bool _soloConsulta;
        private bool _esModoEdicion = false;
        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                btnCancelar.Visible = value;
                lblFormTitulo.Text = value ? "EDITAR CHOFER" : "NUEVO CHOFER";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
            }
        }

        public event EventHandler? AlGuardar;
        public event EventHandler? AlNuevo;
        public event EventHandler? AlDarDeBaja;
        public event EventHandler? AlCancelarEdicion;
        public event EventHandler? AlActualizar;

        private bool _cargando = false;

        private void Control_Load(object? sender, EventArgs e)
        {
            btnNuevo.Click += (s, e) => AlNuevo?.Invoke(this, EventArgs.Empty);
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnDarDeBaja.Click += (s, e) => AlDarDeBaja?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
            btnActualizar.Click += (s, e) => AlActualizar?.Invoke(this, EventArgs.Empty);
            txtTelefono.MaxLength = 10;
            txtTelefono.KeyPress += (s, ke) => { if (!char.IsControl(ke.KeyChar) && !char.IsDigit(ke.KeyChar)) ke.Handled = true; };
            txtNumeroEmergencia.MaxLength = 10;
            txtNumeroEmergencia.KeyPress += (s, ke) => { if (!char.IsControl(ke.KeyChar) && !char.IsDigit(ke.KeyChar)) ke.Handled = true; };
        }

        public void CargarTaxistas(List<Taxista> taxistas)
        {
            _taxistasOriginales = taxistas;
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            _cargando = true;
            string filtro = txtBuscar.Text.Trim().ToLower();
            if (filtro == "" || filtro == "buscar por nombre o teléfono...")
            {
                dgvTaxistas.DataSource = null;
                dgvTaxistas.DataSource = _taxistasOriginales;
            }
            else
            {
                var filtrados = _taxistasOriginales
                    .Where(t => t.Nombre.ToLower().Contains(filtro)
                             || t.Apellidos.ToLower().Contains(filtro)
                             || t.NombreCompleto.ToLower().Contains(filtro)
                             || t.Telefono.Contains(filtro))
                    .ToList();
                dgvTaxistas.DataSource = null;
                dgvTaxistas.DataSource = filtrados;
            }

            ConfigurarColumnas();
            _cargando = false;
        }

        private void ConfigurarColumnas()
        {
            if (dgvTaxistas.Columns["Id"] != null) dgvTaxistas.Columns["Id"].Visible = false;
            if (dgvTaxistas.Columns["Nombre"] != null) dgvTaxistas.Columns["Nombre"].HeaderText = "Nombre";
            if (dgvTaxistas.Columns["Apellidos"] != null) dgvTaxistas.Columns["Apellidos"].HeaderText = "Apellidos";
            if (dgvTaxistas.Columns["Licencia"] != null) { dgvTaxistas.Columns["Licencia"].HeaderText = "Nº Licencia"; dgvTaxistas.Columns["Licencia"].Visible = !_soloConsulta; }
            if (dgvTaxistas.Columns["Telefono"] != null) dgvTaxistas.Columns["Telefono"].HeaderText = "Teléfono";
            if (dgvTaxistas.Columns["Direccion"] != null) dgvTaxistas.Columns["Direccion"].HeaderText = "Dirección";
            if (dgvTaxistas.Columns["RFC"] != null) { dgvTaxistas.Columns["RFC"].HeaderText = "RFC"; dgvTaxistas.Columns["RFC"].Width = 120; dgvTaxistas.Columns["RFC"].Visible = !_soloConsulta; }
            if (dgvTaxistas.Columns["FechaNacimiento"] != null) dgvTaxistas.Columns["FechaNacimiento"].Visible = false;
            if (dgvTaxistas.Columns["FechaVencimientoLicencia"] != null) { dgvTaxistas.Columns["FechaVencimientoLicencia"].HeaderText = "Venc. Licencia"; dgvTaxistas.Columns["FechaVencimientoLicencia"].DefaultCellStyle.Format = "dd/MM/yyyy"; }
            if (dgvTaxistas.Columns["NumeroEmergencia"] != null) { dgvTaxistas.Columns["NumeroEmergencia"].HeaderText = "Emergencia"; dgvTaxistas.Columns["NumeroEmergencia"].Width = 90; dgvTaxistas.Columns["NumeroEmergencia"].Visible = !_soloConsulta; }
            if (dgvTaxistas.Columns["Foto"] != null) dgvTaxistas.Columns["Foto"].Visible = false;
            if (dgvTaxistas.Columns["Activo"] != null) dgvTaxistas.Columns["Activo"].Visible = false;
            if (dgvTaxistas.Columns["EstadoTexto"] != null) { dgvTaxistas.Columns["EstadoTexto"].HeaderText = "Estado"; dgvTaxistas.Columns["EstadoTexto"].Width = 70; }
            if (dgvTaxistas.Columns["Edad"] != null) dgvTaxistas.Columns["Edad"].Visible = false;
            if (dgvTaxistas.Columns["NombreCompleto"] != null) dgvTaxistas.Columns["NombreCompleto"].Visible = false;

            dgvTaxistas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Choferes", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            NombreText = "";
            ApellidosText = "";
            LicenciaText = "";
            TelefonoText = "";
            DireccionText = "";
            RFCText = "";
            FechaNacimientoValue = null;
            FechaVencimientoLicenciaValue = null;
            NumeroEmergenciaText = "";
            ActivoValue = true;
            RutaFoto = null;
            EsModoEdicion = false;
        }

        public Taxista? ObtenerSeleccionado()
        {
            if (dgvTaxistas.SelectedRows.Count > 0)
                return dgvTaxistas.SelectedRows[0].DataBoundItem as Taxista;
            return null;
        }

        private void CargarImagen(string? ruta)
        {
            if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
            {
                try
                {
                    if (picFoto.Image != null)
                    {
                        var old = picFoto.Image;
                        picFoto.Image = null;
                        old.Dispose();
                    }
                    using var img = Image.FromFile(ruta);
                    picFoto.Image = new Bitmap(img);
                }
                catch
                {
                    picFoto.Image = null; // Degradacion suave si el archivo de imagen no es valido
                }
            }
            else
            {
                picFoto.Image = null;
            }
        }

        private void BtnCargarFoto_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Imágenes (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Seleccionar fotografía del chofer"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(dialog.FileName);
                string nombreArchivo = $"chofer_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                string destino = Path.Combine(_directorioFotos, nombreArchivo);
                File.Copy(dialog.FileName, destino, true);
                RutaFoto = destino;
            }
        }

        private void TxtBuscar_Enter(object? sender, EventArgs e)
        {
            if (txtBuscar.Text == "Buscar por nombre o teléfono...")
            {
                txtBuscar.Text = "";
                txtBuscar.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void TxtBuscar_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = "Buscar por nombre o teléfono...";
                txtBuscar.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void TxtBuscar_TextChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
                AplicarFiltro();
        }

        private void DgvTaxistas_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                var taxista = ObtenerSeleccionado();
                if (taxista != null)
                {
                    IdSeleccionado = taxista.Id;
                    NombreText = taxista.Nombre;
                    ApellidosText = taxista.Apellidos;
                    LicenciaText = taxista.Licencia;
                    TelefonoText = taxista.Telefono;
                    DireccionText = taxista.Direccion ?? "";
                    RFCText = taxista.RFC ?? "";
                    FechaNacimientoValue = taxista.FechaNacimiento;
                    FechaVencimientoLicenciaValue = taxista.FechaVencimientoLicencia;
                    NumeroEmergenciaText = taxista.NumeroEmergencia ?? "";
                    ActivoValue = taxista.Activo;
                    RutaFoto = taxista.Foto;
                    EsModoEdicion = true;
                }
            }
        }

        private void DgvTaxistas_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_cargando || e.RowIndex < 0) return;
            var t = dgvTaxistas.Rows[e.RowIndex].DataBoundItem as Taxista;
            if (t != null)
            {
                EsModoEdicion = true;
            }
        }

        public void ModoSoloConsulta()
        {
            _soloConsulta = true;
            panelForm.Enabled = false;
            btnNuevo.Visible = false;
            btnGuardar.Visible = false;
            btnDarDeBaja.Visible = false;

            lblRFC.Visible = false;
            txtRFC.Visible = false;
            lblLicencia.Visible = false;
            txtLicencia.Visible = false;
            lblNumeroEmergencia.Visible = false;
            txtNumeroEmergencia.Visible = false;
        }
    }
}
