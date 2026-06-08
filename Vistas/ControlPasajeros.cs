using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlPasajeros : UserControl
    {
        private bool _esModoEdicion;

        public ControlPasajeros()
        {
            InitializeComponent();
            ConfigurarColumnas();
            ConfigurarEventos();
            LimpiarCampos();
            cmbDireccionOrigen.Enabled = false;
            lblDirOrigen.Text = "Origen (San Miguel el Grande)";
        }

        private void ConfigurarColumnas()
        {
            dgvPasajeros.AutoGenerateColumns = false;
            dgvPasajeros.EnableHeadersVisualStyles = false;
            dgvPasajeros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPasajeros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPasajeros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPasajeros.ColumnHeadersHeight = 30;
            dgvPasajeros.BackgroundColor = Color.White;
            dgvPasajeros.BorderStyle = BorderStyle.None;
            dgvPasajeros.RowHeadersVisible = false;

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Color.FromArgb(241, 245, 249);
            headerStyle.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new Padding(10, 0, 0, 0);
            dgvPasajeros.ColumnHeadersDefaultCellStyle = headerStyle;

            DataGridViewCellStyle defaultStyle = new DataGridViewCellStyle();
            defaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultStyle.Padding = new Padding(10, 0, 0, 0);
            defaultStyle.BackColor = SystemColors.Window;
            defaultStyle.Font = new Font("Segoe UI", 8.75F);
            defaultStyle.ForeColor = SystemColors.ControlText;
            defaultStyle.SelectionBackColor = Color.FromArgb(59, 130, 246);
            defaultStyle.SelectionForeColor = Color.White;
            defaultStyle.WrapMode = DataGridViewTriState.False;
            dgvPasajeros.DefaultCellStyle = defaultStyle;

            dgvPasajeros.Columns.Clear();

            string[][] colDefs = new[]
            {
                new[] { "Id", "Id", "0" },
                new[] { "Nombre", "Nombre", "120" },
                new[] { "Apellidos", "Apellidos", "140" },
                new[] { "Telefono", "Teléfono", "110" },
                new[] { "Edad", "Edad", "60" },
                new[] { "Genero", "Género", "100" },
                new[] { "Destino", "Destino", "150" },
                new[] { "TiempoLlegada", "Hora de llegada", "100" },
                new[] { "Tipo", "Tipo", "100" },
                new[] { "DireccionOrigen", "Dirección de origen", "160" },
                new[] { "HoraSolicitud", "Hora de solicitud", "110" },
                new[] { "PuntoRecogida", "Punto de recogida", "150" },
                new[] { "HoraReservada", "Hora reservada", "110" },
                new[] { "LugaresReservados", "Lugares reservados", "120" },
                new[] { "FechaRegistro", "Fecha de registro", "130" },
                new[] { "NombreCompleto", "Nombre completo", "0" },
            };

            foreach (var c in colDefs)
            {
                int w = int.Parse(c[2]);
                var col = new DataGridViewTextBoxColumn
                {
                    Name = c[0],
                    HeaderText = c[1],
                    DataPropertyName = c[0],
                    Width = w > 0 ? w : 50,
                    FillWeight = w > 0 ? w : 50
                };
                col.Visible = w > 0;
                dgvPasajeros.Columns.Add(col);
            }

            // Formato de fecha para FechaRegistro
            if (dgvPasajeros.Columns["FechaRegistro"] != null)
                dgvPasajeros.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvPasajeros.BringToFront();

            lblTotalPasajeros.AutoSize = false;
            lblTotalPasajeros.Dock = DockStyle.Fill;
            lblTotalPasajeros.TextAlign = ContentAlignment.MiddleLeft;
        }

        public int IdSeleccionado { get; set; }
        public string NombreText { get => txtNombre.Text.Trim(); set => txtNombre.Text = value; }
        public string ApellidosText { get => txtApellidos.Text.Trim(); set => txtApellidos.Text = value; }
        public string TelefonoText { get => txtTelefono.Text.Trim(); set => txtTelefono.Text = value; }
        public int EdadValue { get => (int)numEdad.Value; set => numEdad.Value = Math.Max(numEdad.Minimum, Math.Min(numEdad.Maximum, value)); }
        public string GeneroSeleccionado
        {
            get => cmbGenero.SelectedItem?.ToString() ?? "";
            set { if (!string.IsNullOrEmpty(value) && cmbGenero.Items.Contains(value)) cmbGenero.SelectedItem = value; }
        }
        public string DestinoText
        {
            get => cmbDestino.SelectedItem?.ToString() ?? "";
            set { if (!string.IsNullOrEmpty(value) && cmbDestino.Items.Contains(value)) cmbDestino.SelectedItem = value; }
        }
        public string TipoSeleccionado
        {
            get => cmbTipo.SelectedItem?.ToString() ?? "";
            set
            {
                if (!string.IsNullOrEmpty(value) && cmbTipo.Items.Contains(value))
                {
                    cmbTipo.SelectedItem = value;
                    MostrarCamposReserva(value == "Reservada");
                }
            }
        }
        public string DireccionOrigenText
        {
            get => "San Miguel el Grande";
            set { if (cmbDireccionOrigen.Items.Contains("San Miguel el Grande")) cmbDireccionOrigen.SelectedItem = "San Miguel el Grande"; }
        }
        public string PuntoRecogidaText
        {
            get => cmbPuntoRecogida.SelectedItem?.ToString() ?? "";
            set { if (!string.IsNullOrEmpty(value) && cmbPuntoRecogida.Items.Contains(value)) cmbPuntoRecogida.SelectedItem = value; }
        }
        public TimeSpan? HoraReservadaValue
        {
            get => dtpHoraReservada.Checked ? dtpHoraReservada.Value.TimeOfDay : null;
            set
            {
                if (value.HasValue)
                {
                    dtpHoraReservada.Checked = true;
                    dtpHoraReservada.Value = DateTime.Today.Add(value.Value);
                }
                else
                {
                    dtpHoraReservada.Checked = false;
                }
            }
        }
        public int LugaresReservadosValue { get => (int)numLugares.Value; set => numLugares.Value = Math.Max(numLugares.Minimum, Math.Min(numLugares.Maximum, value)); }
        public TimeSpan? HoraLlegadaValue
        {
            get => dtpHoraLlegada.Checked ? dtpHoraLlegada.Value.TimeOfDay : null;
            set
            {
                if (value.HasValue)
                {
                    dtpHoraLlegada.Checked = true;
                    dtpHoraLlegada.Value = DateTime.Today.Add(value.Value);
                }
                else
                {
                    dtpHoraLlegada.Checked = false;
                }
            }
        }

        public TimeSpan? HoraSolicitudValue
        {
            get => dtpHoraSolicitud.Checked ? dtpHoraSolicitud.Value.TimeOfDay : null;
            set
            {
                if (value.HasValue)
                {
                    dtpHoraSolicitud.Checked = true;
                    dtpHoraSolicitud.Value = DateTime.Today.Add(value.Value);
                }
                else
                {
                    dtpHoraSolicitud.Checked = false;
                }
            }
        }

        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                lblFormTitulo.Text = value ? "EDITAR PASAJERO" : "REGISTRAR PASAJERO";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
                btnCancelar.Visible = value;
            }
        }

        public event EventHandler? AlNuevo;
        public event EventHandler? AlGuardar;
        public event EventHandler? AlModificarSeleccionado;
        public event EventHandler? AlEliminarSeleccionado;
        public event EventHandler? AlCancelarEdicion;

        private void ConfigurarEventos()
        {
            btnNuevo.Click += (s, e) => AlNuevo?.Invoke(this, EventArgs.Empty);
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnEliminar.Click += (s, e) => AlEliminarSeleccionado?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
            txtTelefono.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            dgvPasajeros.SelectionChanged += (s, e) =>
            {
                var p = ObtenerSeleccionado();
                if (p != null)
                {
                    IdSeleccionado = p.Id;
                    NombreText = p.Nombre;
                    ApellidosText = p.Apellidos;
                    TelefonoText = p.Telefono;
                    EdadValue = p.Edad;
                    GeneroSeleccionado = p.Genero;
                    DestinoText = p.Destino ?? "";
                    TipoSeleccionado = p.Tipo ?? "";
                    DireccionOrigenText = p.DireccionOrigen ?? "";
                    HoraSolicitudValue = p.HoraSolicitud;
                    HoraLlegadaValue = p.TiempoLlegada;
                    PuntoRecogidaText = p.PuntoRecogida ?? "";
                    HoraReservadaValue = p.HoraReservada;
                    LugaresReservadosValue = p.LugaresReservados;
                    EsModoEdicion = true;
                }
            };
            dgvPasajeros.CellDoubleClick += (s, e) => AlModificarSeleccionado?.Invoke(this, EventArgs.Empty);
            cmbTipo.SelectedIndexChanged += (s, e) => MostrarCamposReserva(cmbTipo.SelectedItem?.ToString() == "Reservada");
        }

        private void MostrarCamposReserva(bool mostrar)
        {
            cmbPuntoRecogida.Visible = mostrar;
            dtpHoraReservada.Visible = mostrar;
            numLugares.Visible = mostrar;
            lblPtoRecogida.Visible = mostrar;
            lblHoraRes.Visible = mostrar;
            lblLugares.Visible = mostrar;
            lblHora.Visible = !mostrar;
            dtpHoraSolicitud.Visible = !mostrar;
        }

        public void CargarPasajeros(List<Pasajero> pasajeros)
        {
            dgvPasajeros.DataSource = null;
            dgvPasajeros.DataSource = pasajeros;
            lblTotalPasajeros.Text = $"Total pasajeros: {pasajeros.Count}";
        }

        public Pasajero? ObtenerSeleccionado()
        {
            if (dgvPasajeros.SelectedRows.Count == 0) return null;
            return dgvPasajeros.SelectedRows[0].DataBoundItem as Pasajero;
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            NombreText = "";
            ApellidosText = "";
            TelefonoText = "";
            if (cmbDireccionOrigen.Items.Contains("San Miguel el Grande")) cmbDireccionOrigen.SelectedItem = "San Miguel el Grande";
            if (cmbPuntoRecogida.Items.Count > 0) cmbPuntoRecogida.SelectedIndex = -1;
            HoraReservadaValue = null;
            HoraSolicitudValue = null;
            HoraLlegadaValue = null;
            LugaresReservadosValue = 1;
            EdadValue = 0;
            if (cmbDestino.Items.Count > 0) cmbDestino.SelectedIndex = -1;
            if (cmbGenero.Items.Count > 0) cmbGenero.SelectedIndex = -1;
            if (cmbTipo.Items.Count > 0) cmbTipo.SelectedIndex = -1;
            MostrarCamposReserva(false);
            EsModoEdicion = false;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Registro de Pasajeros", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        private void dgvPasajeros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
