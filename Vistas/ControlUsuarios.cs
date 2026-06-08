using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public partial class ControlUsuarios : UserControl, IUsuariosVista
    {
        private bool _cargando;
        private List<Usuario> _todos = new();

        public ControlUsuarios()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        public int IdSeleccionado { get; set; }

        private bool _esModoEdicion = false;
        public bool EsModoEdicion
        {
            get => _esModoEdicion;
            set
            {
                _esModoEdicion = value;
                btnCancelar.Visible = value;
                lblFormTitulo.Text = value ? "EDITAR USUARIO" : "NUEVO USUARIO";
                btnGuardar.Text = value ? "ACTUALIZAR" : "GUARDAR";
            }
        }

        public string UsuarioText { get => txtUsuario.Text.Trim(); set => txtUsuario.Text = value; }
        public string ContrasenaText { get => txtContrasena.Text.Trim(); set => txtContrasena.Text = value; }
        public string NombreCompletoText { get => txtNombreCompleto.Text.Trim(); set => txtNombreCompleto.Text = value; }
        public string RolSeleccionado
        {
            get => cmbRol.Text;
            set
            {
                int index = cmbRol.FindStringExact(value);
                if (index >= 0) cmbRol.SelectedIndex = index;
            }
        }
        public string EstadoValue
        {
            get => cmbEstado.Text;
            set
            {
                int index = cmbEstado.FindStringExact(value);
                if (index >= 0) cmbEstado.SelectedIndex = index;
            }
        }

        public event EventHandler? AlNuevo;
        public event EventHandler? AlGuardar;
        public event EventHandler? AlEliminarSeleccionado;
        public event EventHandler? AlCancelarEdicion;

        private void ConfigurarEventos()
        {
            txtBuscar.GotFocus += (s, e) =>
            {
                if (txtBuscar.Text == "Buscar por nombre de usuario...")
                { txtBuscar.Text = ""; txtBuscar.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42); }
            };
            txtBuscar.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                { txtBuscar.Text = "Buscar por nombre de usuario..."; txtBuscar.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139); }
            };
            txtBuscar.TextChanged += (s, e) => Filtrar();

            btnNuevo.Click += (s, e) =>
            {
                LimpiarCampos();
                AlNuevo?.Invoke(this, EventArgs.Empty);
            };
            btnGuardar.Click += (s, e) => AlGuardar?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => AlCancelarEdicion?.Invoke(this, EventArgs.Empty);
            btnEliminar.Click += (s, e) => AlEliminarSeleccionado?.Invoke(this, EventArgs.Empty);

            dgvUsuarios.SelectionChanged += DgvUsuarios_SelectionChanged;
            dgvUsuarios.CellDoubleClick += DgvUsuarios_CellDoubleClick;
        }

        private void DgvUsuarios_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                var u = ObtenerSeleccionado();
                if (u != null)
                {
                    EsModoEdicion = true;
                    IdSeleccionado = u.Id;
                    UsuarioText = u.NombreUsuario;
                    ContrasenaText = "";
                    NombreCompletoText = u.NombreCompleto;
                    RolSeleccionado = u.Rol;
                    EstadoValue = u.Estado;
                }
            }
        }

        private void DgvUsuarios_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_cargando || e.RowIndex < 0) return;
            var u = dgvUsuarios.Rows[e.RowIndex].DataBoundItem as Usuario;
            if (u != null)
            {
                EsModoEdicion = true;
            }
        }

        public void CargarUsuarios(List<Usuario> usuarios)
        {
            _todos = usuarios;
            Filtrar();
        }

        private void Filtrar()
        {
            var filtro = txtBuscar.Text.Trim().ToLower();
            if (filtro == "" || filtro == "buscar por nombre de usuario...")
            {
                _cargando = true;
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = _todos;
                _cargando = false;
            }
            else
            {
                var filtrados = _todos.Where(u => u.NombreUsuario.ToLower().Contains(filtro)).ToList();
                _cargando = true;
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = filtrados;
                _cargando = false;
            }

            ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            if (dgvUsuarios.Columns["Id"] != null) dgvUsuarios.Columns["Id"].Visible = false;
            if (dgvUsuarios.Columns["ContrasenaHash"] != null) dgvUsuarios.Columns["ContrasenaHash"].Visible = false;
            if (dgvUsuarios.Columns["NombreCompleto"] != null) dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Completo";
            if (dgvUsuarios.Columns["NombreUsuario"] != null) dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";
            if (dgvUsuarios.Columns["Rol"] != null) dgvUsuarios.Columns["Rol"].HeaderText = "Rol";
            if (dgvUsuarios.Columns["EstadoDisplay"] != null) { dgvUsuarios.Columns["EstadoDisplay"].HeaderText = "Estado"; }
            if (dgvUsuarios.Columns["Estado"] != null) dgvUsuarios.Columns["Estado"].Visible = false;

            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Usuarios del Sistema", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void LimpiarCampos()
        {
            IdSeleccionado = 0;
            EsModoEdicion = false;
            UsuarioText = "";
            ContrasenaText = "";
            NombreCompletoText = "";
            RolSeleccionado = "Operador";
            EstadoValue = "Activo";
        }

        public Usuario? ObtenerSeleccionado()
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
                return dgvUsuarios.SelectedRows[0].DataBoundItem as Usuario;
            return null;
        }
    }
}
