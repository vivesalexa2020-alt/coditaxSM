using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlViajes : UserControl, IViajesVista
    {
        private List<Viaje> _viajesActuales = new();
        private List<Vehiculo> _vehiculosDisponibles = new();
        private readonly Label lblTarifaViaje = new();
        private readonly NumericUpDown numTarifaViaje = new();
        private readonly Label lblHoraSalida = new();
        private readonly DateTimePicker dtpHoraSalida = new();
        private readonly Label lblHoraLlegada = new();
        private readonly DateTimePicker dtpHoraLlegada = new();
        private readonly Label lblOrigenFijo = new();
        private readonly CheckBox chkRutaLarga = new();
        private readonly Label lblHoraRegreso = new();
        private readonly DateTimePicker dtpHoraRegreso = new();

        public ControlViajes()
        {
            InitializeComponent();
            AgregarCampoTarifaViaje();
            AgregarCamposHoras();
            AgregarCamposRutaLarga();
            ReordenarFormulario();
            ConfigurarEventos();
            ConfigurarGrillaViajes();
            ConfigurarGrillaPasajeros();
            ActivarFiltro(btnFiltroHoy);
        }

        // ─── Implementación de IViajesVista ──────────────────────────────────

        public string FiltroActual
        {
            get
            {
                if (btnFiltroManana.Tag as string == "activo") return "manana";
                if (btnFiltroTodos.Tag as string == "activo") return "todos";
                return "hoy";
            }
        }

        public string FolioViaje
        {
            get => txtFolio.Text;
            set => txtFolio.Text = value;
        }

        public DateTime FechaProgramadaValue
        {
            get => dtpFechaProgramada.Value;
            set => dtpFechaProgramada.Value = value;
        }

        public TimeSpan HoraProgramadaValue
        {
            get => dtpHoraProgramada.Value.TimeOfDay;
            set => dtpHoraProgramada.Value = DateTime.Today.Add(value);
        }

        public int TaxistaSeleccionadoId =>
            cmbTaxistasForm.SelectedValue is int id ? id : 0;

        public int VehiculoSeleccionadoId =>
            cmbVehiculosForm.SelectedValue is int id ? id : 0;

        public string RutaDestinoFinalText => cmbRutaFinal.Text.Trim();
        public decimal TarifaValue { get => numTarifaViaje.Value; set => numTarifaViaje.Value = Math.Max(numTarifaViaje.Minimum, Math.Min(numTarifaViaje.Maximum, value)); }
        public string ObservacionesGeneralesText => txtObservacionesGenerales.Text.Trim();

        public string EstadoSeleccionado
        {
            get => cmbEstado.Text;
            set => cmbEstado.Text = value;
        }

        public TimeSpan? HoraSalidaValue
        {
            get => dtpHoraSalida.Checked ? dtpHoraSalida.Value.TimeOfDay : null;
            set
            {
                if (value.HasValue)
                {
                    dtpHoraSalida.Checked = true;
                    dtpHoraSalida.Value = DateTime.Today.Add(value.Value);
                }
                else
                {
                    dtpHoraSalida.Checked = false;
                }
            }
        }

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

        public bool EsRutaLarga
        {
            get => chkRutaLarga.Checked;
            set
            {
                chkRutaLarga.Checked = value;
                dtpHoraRegreso.Enabled = value;
            }
        }

        public TimeSpan? HoraRegresoValue
        {
            get => dtpHoraRegreso.Checked ? dtpHoraRegreso.Value.TimeOfDay : null;
            set
            {
                if (value.HasValue)
                {
                    dtpHoraRegreso.Checked = true;
                    dtpHoraRegreso.Value = DateTime.Today.Add(value.Value);
                }
                else
                {
                    dtpHoraRegreso.Checked = false;
                }
            }
        }

        public int ViajeEditandoId { get; set; }

        private bool _modoEdicion;
        public bool ModoEdicion
        {
            get => _modoEdicion;
            set
            {
                _modoEdicion = value;
                lblFormTitulo.Text = value ? "EDITAR VIAJE" : "REGISTRO DE VIAJE";
                btnGuardarViaje.Text = value ? "✓  ACTUALIZAR VIAJE" : "✓  GUARDAR VIAJE";
            }
        }

        // Eventos
        public event EventHandler? AlNuevoViaje;
        public event EventHandler? AlGuardarViaje;
        public event EventHandler? AlCancelarFormulario;
        public event EventHandler? AlFiltrar;
        public event EventHandler? AlAgregarPasajero;
        public event EventHandler? AlQuitarPasajero;
        public event EventHandler? AlEditarViaje;
        public event EventHandler? AlEliminarViaje;
        public event EventHandler? AlTaxistaCambiado;

        // ─── Configuración ───────────────────────────────────────────────────

        private void ReordenarFormulario()
        {
            bool simplified = !panelTituloPasajeros.Visible;
            int y = 15;
            const int left = 18;
            const int right = 268;
            const int full = 490;

            lblFormTitulo.Location = new Point(left, y); y += 42;

            lblFolioLabel.Location = new Point(left, y);
            lblEstadoLabel.Location = new Point(210, y); y += 21;

            txtFolio.Location = new Point(left, y);
            cmbEstado.Location = new Point(210, y); y += 33;

            lblFechaProgramada.Location = new Point(left, y);
            lblHoraProgramada.Location = new Point(228, y); y += 21;

            dtpFechaProgramada.Location = new Point(left, y);
            dtpHoraProgramada.Location = new Point(228, y); y += 33;

            lblTaxistaForm.Location = new Point(left, y); y += 21;
            cmbTaxistasForm.Location = new Point(left, y); y += 33;

            lblVehiculoForm.Location = new Point(left, y); y += 21;
            cmbVehiculosForm.Location = new Point(left, y); y += 33;

            lblOrigenFijo.Location = new Point(left, y); y += 21;
            lblOrigenFijo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOrigenFijo.ForeColor = Color.FromArgb(71, 85, 105);
            lblOrigenFijo.Size = new Size(full, 18);
            lblOrigenFijo.Text = "Origen: San Miguel el Grande";
            panelFormViaje.Controls.Add(lblOrigenFijo); y += 26;

            lblRutaFinal.Location = new Point(left, y); y += 21;
            cmbRutaFinal.Location = new Point(left, y); y += 33;

            lblTarifaViaje.Location = new Point(left, y); y += 21;
            numTarifaViaje.Location = new Point(left, y); y += 33;

            lblObservacionesGenerales.Location = new Point(left, y); y += 21;
            txtObservacionesGenerales.Location = new Point(left, y);
            txtObservacionesGenerales.Size = new Size(full, simplified ? 90 : 55);
            y += txtObservacionesGenerales.Height + 12;

            chkRutaLarga.Location = new Point(left, y); y += 28;

            lblHoraRegreso.Location = new Point(left, y); y += 21;
            dtpHoraRegreso.Location = new Point(left, y); y += 33;

            lblHoraSalida.Location = new Point(left, y);
            lblHoraLlegada.Location = new Point(right, y); y += 21;

            dtpHoraSalida.Location = new Point(left, y);
            dtpHoraLlegada.Location = new Point(right, y); y += 33;

            if (!simplified)
            {
                panelTituloPasajeros.Location = new Point(left, y); y += 45;
                dgvPasajeros.Location = new Point(left, y);
                dgvPasajeros.Size = new Size(full, 155);
                y += 155 + 12;
            }

            panelBotonesForm.Location = new Point(left, y);
        }

        private void ConfigurarEventos()
        {
            btnNuevoViaje.Click += (s, e) => AlNuevoViaje?.Invoke(this, EventArgs.Empty);
            btnGuardarViaje.Click += (s, e) => AlGuardarViaje?.Invoke(this, EventArgs.Empty);
            btnCancelarForm.Click += (s, e) => AlCancelarFormulario?.Invoke(this, EventArgs.Empty);
            btnAgregarPasajero.Click += (s, e) => AlAgregarPasajero?.Invoke(this, EventArgs.Empty);
            btnQuitarPasajero.Click += (s, e) => AlQuitarPasajero?.Invoke(this, EventArgs.Empty);

            btnFiltroHoy.Click += (s, e) => { ActivarFiltro(btnFiltroHoy); AlFiltrar?.Invoke(this, EventArgs.Empty); };
            btnFiltroManana.Click += (s, e) => { ActivarFiltro(btnFiltroManana); AlFiltrar?.Invoke(this, EventArgs.Empty); };
            btnFiltroTodos.Click += (s, e) => { ActivarFiltro(btnFiltroTodos); AlFiltrar?.Invoke(this, EventArgs.Empty); };

            dgvViajes.SelectionChanged += (s, e) => { if (dgvViajes.SelectedRows.Count > 0) AlEditarViaje?.Invoke(this, EventArgs.Empty); };
            dgvViajes.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AlEditarViaje?.Invoke(this, EventArgs.Empty); };
            btnEditarViaje.Click += (s, e) => AlEditarViaje?.Invoke(this, EventArgs.Empty);
            btnEliminarViaje.Click += (s, e) => AlEliminarViaje?.Invoke(this, EventArgs.Empty);
            cmbRutaFinal.SelectedIndexChanged += (s, e) =>
            {
                if (cmbRutaFinal.SelectedItem is RutaPrecio ruta)
                {
                    TarifaValue = ruta.Precio;
                }
            };

            cmbTaxistasForm.SelectedIndexChanged += (s, e) =>
            {
                AlTaxistaCambiado?.Invoke(this, EventArgs.Empty);
            };

            // Hover
            btnNuevoViaje.MouseEnter += (s, e) => btnNuevoViaje.BackColor = Color.FromArgb(5, 150, 105);
            btnNuevoViaje.MouseLeave += (s, e) => btnNuevoViaje.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardarViaje.MouseEnter += (s, e) => btnGuardarViaje.BackColor = Color.FromArgb(5, 150, 105);
            btnGuardarViaje.MouseLeave += (s, e) => btnGuardarViaje.BackColor = Color.FromArgb(16, 185, 129);
            btnCancelarForm.MouseEnter += (s, e) => btnCancelarForm.BackColor = Color.FromArgb(71, 85, 105);
            btnCancelarForm.MouseLeave += (s, e) => btnCancelarForm.BackColor = Color.FromArgb(100, 116, 139);
        }

        private void AgregarCamposHoras()
        {
            lblHoraSalida.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHoraSalida.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraSalida.Size = new Size(240, 18);
            lblHoraSalida.Text = "Hora de Salida";

            dtpHoraSalida.Format = DateTimePickerFormat.Time;
            dtpHoraSalida.ShowCheckBox = true;
            dtpHoraSalida.Checked = false;
            dtpHoraSalida.CustomFormat = "HH:mm";
            dtpHoraSalida.Size = new Size(240, 25);

            lblHoraLlegada.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHoraLlegada.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraLlegada.Size = new Size(240, 18);
            lblHoraLlegada.Text = "Hora de Llegada";

            dtpHoraLlegada.Format = DateTimePickerFormat.Time;
            dtpHoraLlegada.ShowCheckBox = true;
            dtpHoraLlegada.Checked = false;
            dtpHoraLlegada.CustomFormat = "HH:mm";
            dtpHoraLlegada.Size = new Size(240, 25);

            panelFormViaje.Controls.Add(lblHoraSalida);
            panelFormViaje.Controls.Add(dtpHoraSalida);
            panelFormViaje.Controls.Add(lblHoraLlegada);
            panelFormViaje.Controls.Add(dtpHoraLlegada);
        }

        private void AgregarCamposRutaLarga()
        {
            chkRutaLarga.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkRutaLarga.ForeColor = Color.FromArgb(71, 85, 105);
            chkRutaLarga.Size = new Size(240, 24);
            chkRutaLarga.Text = "Ruta larga (viaje redondo)";
            chkRutaLarga.CheckedChanged += (s, e) => dtpHoraRegreso.Enabled = chkRutaLarga.Checked;

            lblHoraRegreso.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHoraRegreso.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraRegreso.Size = new Size(240, 18);
            lblHoraRegreso.Text = "Hora de Regreso";

            dtpHoraRegreso.Format = DateTimePickerFormat.Time;
            dtpHoraRegreso.ShowCheckBox = true;
            dtpHoraRegreso.Checked = false;
            dtpHoraRegreso.Enabled = false;
            dtpHoraRegreso.CustomFormat = "HH:mm";
            dtpHoraRegreso.Size = new Size(240, 25);

            panelFormViaje.Controls.Add(chkRutaLarga);
            panelFormViaje.Controls.Add(lblHoraRegreso);
            panelFormViaje.Controls.Add(dtpHoraRegreso);
        }

        private void AgregarCampoTarifaViaje()
        {
            lblTarifaViaje.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTarifaViaje.ForeColor = Color.FromArgb(71, 85, 105);
            lblTarifaViaje.Size = new Size(490, 18);
            lblTarifaViaje.Text = "Tarifa del Viaje ($)";

            numTarifaViaje.DecimalPlaces = 2;
            numTarifaViaje.Font = new Font("Segoe UI", 10F);
            numTarifaViaje.Increment = 10;
            numTarifaViaje.Maximum = 999999;
            numTarifaViaje.Size = new Size(490, 25);
            numTarifaViaje.ThousandsSeparator = true;

            panelFormViaje.Controls.Add(lblTarifaViaje);
            panelFormViaje.Controls.Add(numTarifaViaje);
        }

        private void ActivarFiltro(Button btnActivo)
        {
            foreach (var btn in new[] { btnFiltroHoy, btnFiltroManana, btnFiltroTodos })
            {
                btn.Tag = null;
                btn.BackColor = Color.FromArgb(241, 245, 249);
                btn.ForeColor = Color.FromArgb(71, 85, 105);
            }
            btnActivo.Tag = "activo";
            btnActivo.BackColor = Color.FromArgb(16, 185, 129);
            btnActivo.ForeColor = Color.White;
        }

        private void ConfigurarGrillaViajes()
        {
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colFolio", HeaderText = "Folio", Width = 95 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colFecha", HeaderText = "Fecha", Width = 110 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colHora", HeaderText = "Hora", Width = 52 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRuta",
                HeaderText = "Ruta Final",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTarifa", HeaderText = "Tarifa", Width = 72 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTaxista", HeaderText = "Taxista", Width = 95 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colPax", HeaderText = "Pasajeros", Width = 65 });
            dgvViajes.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colEstado", HeaderText = "Estado", Width = 80 });
        }

        private void ConfigurarGrillaPasajeros()
        {
            dgvPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colNombre", HeaderText = "Nombre del Pasajero", Width = 155 });

            dgvPasajeros.Columns.Add(new DataGridViewCheckBoxColumn
            { Name = "colMenor", HeaderText = "¿Menor?", Width = 62 });

            dgvPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDestinoPax",
                HeaderText = "Destino / Ruta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colPrecioPax", HeaderText = "Precio $", Width = 72 });

            dgvPasajeros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colObsPax", HeaderText = "Observación", Width = 90 });
        }

        // ─── Métodos de IViajesVista ─────────────────────────────────────────

        public void CargarListaViajes(List<Viaje> viajes)
        {
            _viajesActuales = viajes;
            dgvViajes.Rows.Clear();
            foreach (var v in viajes)
            {
                int i = dgvViajes.Rows.Add();
                dgvViajes.Rows[i].Cells["colFolio"].Value = v.Folio;

                var cult = new System.Globalization.CultureInfo("es-MX");
                string fechaStr = v.FechaProgramada.ToString("dddd, dd 'de' MMMM", cult);
                dgvViajes.Rows[i].Cells["colFecha"].Value = char.ToUpper(fechaStr[0]) + fechaStr.Substring(1);
                dgvViajes.Rows[i].Cells["colFecha"].ToolTipText = v.FechaProgramada.ToString("dd-MM-yyyy");

                dgvViajes.Rows[i].Cells["colHora"].Value = v.FechaHoraProgramada.ToString("HH:mm");
                dgvViajes.Rows[i].Cells["colRuta"].Value = v.EsRutaLarga
                    ? $"{v.RutaDestinoFinal} (Ruta larga)"
                    : v.RutaDestinoFinal;
                dgvViajes.Rows[i].Cells["colTarifa"].Value = v.Tarifa.ToString("C2");
                dgvViajes.Rows[i].Cells["colTaxista"].Value = v.NombreTaxista.Split(' ')[0];
                dgvViajes.Rows[i].Cells["colPax"].Value = v.TotalPasajeros;
                dgvViajes.Rows[i].Cells["colEstado"].Value = v.Estado;

                switch (v.Estado)
                {
                    case "Completado":
                        dgvViajes.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                        dgvViajes.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                        break;
                    case "Cancelado":
                        dgvViajes.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        dgvViajes.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                        break;
                    case "En Curso":
                        dgvViajes.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                        dgvViajes.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                        break;
                    case "Programado":
                        dgvViajes.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                        dgvViajes.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(133, 77, 14);
                        break;
                    default:
                        dgvViajes.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        dgvViajes.Rows[i].DefaultCellStyle.ForeColor = Color.Black;
                        break;
                }
            }
        }

        public void CargarSelectores(List<Taxista> taxistas, List<Vehiculo> vehiculos, List<RutaPrecio> rutas)
        {
            _vehiculosDisponibles = vehiculos;

            cmbTaxistasForm.DataSource = null;
            cmbTaxistasForm.DisplayMember = "Nombre";
            cmbTaxistasForm.ValueMember = "Id";
            cmbTaxistasForm.DataSource = taxistas;

            cmbVehiculosForm.DataSource = null;
            cmbVehiculosForm.DisplayMember = "Descripcion";
            cmbVehiculosForm.ValueMember = "Id";
            cmbVehiculosForm.DataSource = vehiculos;

            cmbRutaFinal.DataSource = null;
            cmbRutaFinal.DataSource = rutas;
            cmbRutaFinal.DisplayMember = "NombreRuta";
            cmbRutaFinal.ValueMember = "Id";
        }

        public void FiltrarVehiculos(List<Vehiculo> vehiculos)
        {
            _vehiculosDisponibles = vehiculos;
            cmbVehiculosForm.DataSource = null;
            cmbVehiculosForm.DisplayMember = "Descripcion";
            cmbVehiculosForm.ValueMember = "Id";
            cmbVehiculosForm.DataSource = vehiculos;
        }

        public void MostrarFormulario()
        {
            panelBienvenida.Visible = false;
            panelFormViaje.Visible = true;
        }

        public void OcultarFormulario()
        {
            panelFormViaje.Visible = false;
            panelBienvenida.Visible = true;
        }

        public void LimpiarFormulario()
        {
            txtFolio.Clear();
            txtObservacionesGenerales.Clear();
            TarifaValue = 0;
            dtpFechaProgramada.Value = DateTime.Today;
            dtpHoraProgramada.Value = DateTime.Today.AddHours(8);
            cmbEstado.SelectedIndex = 0;
            if (cmbTaxistasForm.Items.Count > 0) cmbTaxistasForm.SelectedIndex = 0;
            if (cmbVehiculosForm.Items.Count > 0) cmbVehiculosForm.SelectedIndex = 0;
            if (cmbRutaFinal.Items.Count > 0) cmbRutaFinal.SelectedIndex = 0;
            HoraSalidaValue = null;
            HoraLlegadaValue = null;
            EsRutaLarga = false;
            HoraRegresoValue = null;
            dgvPasajeros.Rows.Clear();

            HabilitarControlesFormulario(true);
        }

        public void HabilitarControlesFormulario(bool habilitado)
        {
            dtpFechaProgramada.Enabled = habilitado;
            dtpHoraProgramada.Enabled = habilitado;
            cmbTaxistasForm.Enabled = habilitado;
            cmbVehiculosForm.Enabled = habilitado;
            cmbRutaFinal.Enabled = habilitado;
            numTarifaViaje.Enabled = habilitado;
            txtObservacionesGenerales.Enabled = habilitado;
            chkRutaLarga.Enabled = habilitado;
            dtpHoraRegreso.Enabled = habilitado && chkRutaLarga.Checked;
            btnAgregarPasajero.Enabled = habilitado;
            btnQuitarPasajero.Enabled = habilitado;
            dgvPasajeros.ReadOnly = !habilitado;

            // cmbEstado y btnGuardarViaje siempre se mantienen habilitados para cambiar el estado.
            cmbEstado.Enabled = true;
            btnGuardarViaje.Enabled = true;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Módulo de Viajes", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void AgregarFilaPasajero()
        {
            int idx = dgvPasajeros.Rows.Add();
            dgvPasajeros.Rows[idx].Cells["colPrecioPax"].Value = "0.00";
            dgvPasajeros.Rows[idx].Cells["colMenor"].Value = false;
            dgvPasajeros.Rows[idx].Cells["colDestinoPax"].Value = RutaDestinoFinalText;
            dgvPasajeros.CurrentCell = dgvPasajeros.Rows[idx].Cells["colNombre"];
            dgvPasajeros.BeginEdit(true);
        }

        public void QuitarFilaPasajeroSeleccionada()
        {
            if (dgvPasajeros.SelectedRows.Count > 0 && !dgvPasajeros.SelectedRows[0].IsNewRow)
                dgvPasajeros.Rows.RemoveAt(dgvPasajeros.SelectedRows[0].Index);
        }

        public void ConfigurarModoSimplificado(bool simplificado)
        {
            panelTituloPasajeros.Visible = !simplificado;
            dgvPasajeros.Visible = !simplificado;
            btnAgregarPasajero.Visible = !simplificado;
            btnQuitarPasajero.Visible = !simplificado;
            lblEstadoLabel.Visible = !simplificado;
            cmbEstado.Visible = !simplificado;
            btnFiltroManana.Visible = !simplificado;
            btnFiltroTodos.Visible = !simplificado;

            if (simplificado)
                lblRutaFinal.Text = "Destino del Viaje";
            else
                lblRutaFinal.Text = "Ruta Destino Final (Punto B del Chofer)";

            ReordenarFormulario();
        }

        public void CargarPasajerosEdicion(List<PasajeroViaje> pasajeros)
        {
            dgvPasajeros.Rows.Clear();
            foreach (var pax in pasajeros)
            {
                int i = dgvPasajeros.Rows.Add();
                dgvPasajeros.Rows[i].Cells["colNombre"].Value = pax.NombrePasajero;
                dgvPasajeros.Rows[i].Cells["colMenor"].Value = pax.EsMenor;
                dgvPasajeros.Rows[i].Cells["colDestinoPax"].Value = pax.RutaDestino;
                dgvPasajeros.Rows[i].Cells["colPrecioPax"].Value = pax.Precio.ToString("N2");
                dgvPasajeros.Rows[i].Cells["colObsPax"].Value = pax.Observacion;
            }
        }

        public List<PasajeroViaje> ObtenerPasajeros()
        {
            var lista = new List<PasajeroViaje>();
            foreach (DataGridViewRow fila in dgvPasajeros.Rows)
            {
                if (fila.IsNewRow) continue;
                string nombre = fila.Cells["colNombre"].Value?.ToString()?.Trim() ?? "";
                if (string.IsNullOrEmpty(nombre)) continue;

                bool esMenor = fila.Cells["colMenor"].Value is bool b && b;
                string destino = fila.Cells["colDestinoPax"].Value?.ToString()?.Trim() ?? RutaDestinoFinalText;
                decimal.TryParse(fila.Cells["colPrecioPax"].Value?.ToString(), out decimal precio);
                string obs = fila.Cells["colObsPax"].Value?.ToString()?.Trim() ?? "";

                lista.Add(new PasajeroViaje
                {
                    NombrePasajero = nombre,
                    EsMenor = esMenor,
                    RutaDestino = string.IsNullOrEmpty(destino) ? RutaDestinoFinalText : destino,
                    Precio = precio,
                    Observacion = obs
                });
            }
            return lista;
        }

        public Viaje? ObtenerViajeSeleccionado()
        {
            if (dgvViajes.SelectedRows.Count == 0) return null;
            int index = dgvViajes.SelectedRows[0].Index;
            return (index >= 0 && index < _viajesActuales.Count) ? _viajesActuales[index] : null;
        }

        private void lblHoraProgramada_Click(object sender, EventArgs e)
        {

        }
    }
}
