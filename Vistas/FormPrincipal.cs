using System;
using System.Windows.Forms;

namespace TaxisSMG.Vistas
{
    public partial class FormPrincipal : Form, IFormPrincipalVista
    {
        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurarSidebar();
        }

        public void CargarVista(UserControl vistaControl)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => CargarVista(vistaControl)));
                return;
            }

            panelSidebar.Visible = false;
            panelTopBar.Visible = false;
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Controls.Clear();
            vistaControl.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(vistaControl);
        }

        public void MostrarMensaje(string mensaje, string titulo = "Información", bool esError = false)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public string NombreUsuarioActivo
        {
            set => lblNombreUsuario.Text = $"Usuario: {value}";
        }

        public string RolUsuarioActivo
        {
            set => lblRolUsuario.Text = $"Rol: {value}";
        }

        public event EventHandler? AlSeleccionarInicio;
        public event EventHandler? AlSeleccionarPasajero;
        
        public event EventHandler? AlSeleccionarTaxisChoferes;
        public event EventHandler? AlSeleccionarPaqueteria;
        public event EventHandler? AlSeleccionarHistorial;
        public event EventHandler? AlSeleccionarTaxistas;
        public event EventHandler? AlSeleccionarReportes;
        public event EventHandler? AlSeleccionarConfiguracion;
        public event EventHandler? AlSeleccionarUsuarios;
        public event EventHandler? AlSeleccionarCierreTurno;
        public event EventHandler? AlCerrarSesion;

        public event EventHandler? AlSeleccionarAdminChoferes;
        public event EventHandler? AlSeleccionarAdminUnidades;
        public event EventHandler? AlSeleccionarAdminUsuarios;
        public event EventHandler? AlSeleccionarAdminReportes;

        public event EventHandler? AlSeleccionarGestionViajes;

        public void ActualizarTituloModulo(string titulo)
        {
            lblTituloModulo.Text = titulo;
        }

        public void MostrarDashboard(UserControl dashboardView)
        {
            panelSidebar.Visible = true;
            panelTopBar.Visible = true;
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Controls.Clear();
            dashboardView.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(dashboardView);
        }

        private void ConfigurarSidebar()
        {
            Color colorHover = Color.FromArgb(51, 65, 85);
            Color colorNormal = Color.FromArgb(30, 41, 59);
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnCerrarSesion)
                {
                    btn.MouseEnter += (s, e) => btn.BackColor = colorHover;
                    btn.MouseLeave += (s, e) => btn.BackColor = colorNormal;
                }
            }
            btnCerrarSesion.MouseEnter += (s, e) => btnCerrarSesion.BackColor = Color.FromArgb(220, 38, 38);
            btnCerrarSesion.MouseLeave += (s, e) => btnCerrarSesion.BackColor = Color.FromArgb(239, 68, 68);
        }

        public void ConfigurarMenuPorRol(string rol)
        {
            if (rol == "Operador")
            {
                btnAdminChoferes.Visible  = false;
                btnAdminUnidades.Visible  = false;
                btnAdminUsuarios.Visible  = false;
                btnAdminReportes.Visible  = false;

                btnInicio.Visible        = true;
                btnPasajero.Visible      = true;
                btnTaxisChoferes.Visible = true;
                btnPaqueteria.Visible    = true;
                btnHistorial.Visible     = true;
                btnReportes.Visible      = true;
                btnCierreTurno.Visible   = true;

                btnTaxistas.Visible      = false;
                btnConfiguracion.Visible = false;
                btnUsuarios.Visible      = false;
                btnInicio.Text           = "Inicio";
                btnPasajero.Text         = "Pasajero";
                btnTaxisChoferes.Text    = "Taxis/Choferes";
                btnPaqueteria.Text       = "Paquetería";
                btnHistorial.Text        = "Historial";
                btnCierreTurno.Text      = "Cierre de Turno";
            }
            else
            {
                btnAdminChoferes.Visible  = true;
                btnAdminUnidades.Visible  = true;
                btnAdminUsuarios.Visible  = true;
                btnAdminReportes.Visible  = true;

                btnInicio.Visible        = true;
                btnPasajero.Visible      = false;
                btnTaxisChoferes.Visible = false;
                btnPaqueteria.Visible    = false;
                btnHistorial.Visible     = false;
                btnReportes.Visible      = false;
                btnCierreTurno.Visible   = false;

                btnTaxistas.Visible      = false;
                btnConfiguracion.Visible = true;
                btnUsuarios.Visible      = false;

                btnAdminChoferes.Text  = "Gestión de Choferes";
                btnAdminUnidades.Text  = "Gestión de Unidades";
                btnAdminUsuarios.Text  = "Gestión de Usuarios";
                btnAdminReportes.Text  = "Reportes y Finanzas";
                btnConfiguracion.Text  = "Configuración";
                btnConfiguracion.IconChar = FontAwesome.Sharp.IconChar.Gear;
            }
        }

        private void BtnInicio_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "INICIO";
            AlSeleccionarInicio?.Invoke(this, EventArgs.Empty);
        }

        private void BtnPasajero_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "PASAJERO";
            AlSeleccionarPasajero?.Invoke(this, EventArgs.Empty);
        }

        private void BtnTaxisChoferes_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "TAXIS / CHOFERES";
            AlSeleccionarTaxisChoferes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnPaqueteria_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "PAQUETERÍA";
            AlSeleccionarPaqueteria?.Invoke(this, EventArgs.Empty);
        }

        private void BtnHistorial_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "HISTORIAL";
            AlSeleccionarHistorial?.Invoke(this, EventArgs.Empty);
        }

        private void BtnTaxistas_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "REGISTRO DE TAXISTAS";
            AlSeleccionarTaxistas?.Invoke(this, EventArgs.Empty);
        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "VISUALIZACIÓN DE REPORTES";
            AlSeleccionarReportes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnConfiguracion_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "REGISTRO DE TARIFAS";
            AlSeleccionarConfiguracion?.Invoke(this, EventArgs.Empty);
        }

        private void BtnUsuario_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "REGISTRO DE USUARIOS DEL SISTEMA";
            AlSeleccionarUsuarios?.Invoke(this, EventArgs.Empty);
        }

        private void BtnCierreTurno_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "CIERRE DE TURNO";
            AlSeleccionarCierreTurno?.Invoke(this, EventArgs.Empty);
        }

        private void BtnAdminChoferes_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "GESTIÓN DE CHOFERES";
            AlSeleccionarAdminChoferes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnAdminUnidades_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "GESTIÓN DE UNIDADES";
            AlSeleccionarAdminUnidades?.Invoke(this, EventArgs.Empty);
        }

        private void BtnAdminUsuarios_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "GESTIÓN DE USUARIOS DEL SISTEMA";
            AlSeleccionarAdminUsuarios?.Invoke(this, EventArgs.Empty);
        }

        private void BtnAdminReportes_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "REPORTES Y FINANZAS";
            AlSeleccionarAdminReportes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnGestionViajes_Click(object sender, EventArgs e)
        {
            lblTituloModulo.Text = "GESTIÓN DE VIAJES";
            AlSeleccionarGestionViajes?.Invoke(this, EventArgs.Empty);
        }

        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            AlCerrarSesion?.Invoke(this, EventArgs.Empty);
        }
    }
}
