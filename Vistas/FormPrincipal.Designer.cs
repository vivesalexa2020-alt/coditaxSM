namespace TaxisSMG.Vistas
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel panelInfoUsuario;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Label lblRolUsuario;
        private FontAwesome.Sharp.IconButton btnInicio;
        private FontAwesome.Sharp.IconButton btnAdminChoferes;
        private FontAwesome.Sharp.IconButton btnAdminUnidades;
        private FontAwesome.Sharp.IconButton btnAdminUsuarios;
        private FontAwesome.Sharp.IconButton btnAdminReportes;
        private FontAwesome.Sharp.IconButton btnPasajero;

        private FontAwesome.Sharp.IconButton btnGestionViajes;
        private FontAwesome.Sharp.IconButton btnTaxisChoferes;
        private FontAwesome.Sharp.IconButton btnPaqueteria;
        private FontAwesome.Sharp.IconButton btnHistorial;
        private FontAwesome.Sharp.IconButton btnTaxistas;
        private FontAwesome.Sharp.IconButton btnReportes;
        private FontAwesome.Sharp.IconButton btnConfiguracion;
        private FontAwesome.Sharp.IconButton btnUsuarios;
        private FontAwesome.Sharp.IconButton btnCierreTurno;
        private FontAwesome.Sharp.IconButton btnCerrarSesion;
        private System.Windows.Forms.Panel panelSeparadorMenu;
        private System.Windows.Forms.Label lblTituloModulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            btnReportes = new FontAwesome.Sharp.IconButton();
            btnConfiguracion = new FontAwesome.Sharp.IconButton();
            btnTaxistas = new FontAwesome.Sharp.IconButton();
            btnUsuarios = new FontAwesome.Sharp.IconButton();
            btnCierreTurno = new FontAwesome.Sharp.IconButton();
            btnHistorial = new FontAwesome.Sharp.IconButton();
            btnPaqueteria = new FontAwesome.Sharp.IconButton();
            btnTaxisChoferes = new FontAwesome.Sharp.IconButton();
            btnGestionViajes = new FontAwesome.Sharp.IconButton();

            btnPasajero = new FontAwesome.Sharp.IconButton();
            btnInicio = new FontAwesome.Sharp.IconButton();
            btnAdminChoferes = new FontAwesome.Sharp.IconButton();
            btnAdminUnidades = new FontAwesome.Sharp.IconButton();
            btnAdminUsuarios = new FontAwesome.Sharp.IconButton();
            btnAdminReportes = new FontAwesome.Sharp.IconButton();
            panelSeparadorMenu = new Panel();
            panelInfoUsuario = new Panel();
            lblRolUsuario = new Label();
            lblNombreUsuario = new Label();
            lblLogo = new Label();
            btnCerrarSesion = new FontAwesome.Sharp.IconButton();
            panelTopBar = new Panel();
            lblTituloModulo = new Label();
            panelContenedor = new Panel();
            panelSidebar.SuspendLayout();
            panelInfoUsuario.SuspendLayout();
            panelTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(30, 41, 59);
            panelSidebar.Controls.Add(btnAdminReportes);
            panelSidebar.Controls.Add(btnAdminUsuarios);
            panelSidebar.Controls.Add(btnAdminUnidades);
            panelSidebar.Controls.Add(btnAdminChoferes);
            panelSidebar.Controls.Add(btnReportes);
            panelSidebar.Controls.Add(btnConfiguracion);
            panelSidebar.Controls.Add(btnTaxistas);
            panelSidebar.Controls.Add(btnUsuarios);
            panelSidebar.Controls.Add(btnCierreTurno);
            panelSidebar.Controls.Add(btnHistorial);
            panelSidebar.Controls.Add(btnPaqueteria);
            panelSidebar.Controls.Add(btnTaxisChoferes);
            panelSidebar.Controls.Add(btnGestionViajes);

            panelSidebar.Controls.Add(btnPasajero);
            panelSidebar.Controls.Add(btnInicio);
            panelSidebar.Controls.Add(panelSeparadorMenu);
            panelSidebar.Controls.Add(panelInfoUsuario);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(btnCerrarSesion);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(3, 4, 3, 4);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(286, 1000);
            panelSidebar.TabIndex = 0;
            // 
            // btnReportes
            // 
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.Dock = DockStyle.Top;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI Semibold", 10F);
            btnReportes.ForeColor = Color.FromArgb(241, 245, 249);
            btnReportes.IconChar = FontAwesome.Sharp.IconChar.BarChart;
            btnReportes.IconColor = Color.FromArgb(241, 245, 249);
            btnReportes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReportes.IconSize = 25;
            btnReportes.ImageAlign = ContentAlignment.MiddleLeft;
            btnReportes.Location = new Point(0, 873);
            btnReportes.Margin = new Padding(3, 4, 3, 4);
            btnReportes.Name = "btnReportes";
            btnReportes.Padding = new Padding(17, 0, 0, 0);
            btnReportes.Size = new Size(286, 60);
            btnReportes.TabIndex = 5;
            btnReportes.Text = "Visualizar Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReportes.UseVisualStyleBackColor = true;
            btnReportes.Click += BtnReportes_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Cursor = Cursors.Hand;
            btnConfiguracion.Dock = DockStyle.Top;
            btnConfiguracion.FlatAppearance.BorderSize = 0;
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.Font = new Font("Segoe UI Semibold", 10F);
            btnConfiguracion.ForeColor = Color.FromArgb(241, 245, 249);
            btnConfiguracion.IconChar = FontAwesome.Sharp.IconChar.Cogs;
            btnConfiguracion.IconColor = Color.FromArgb(241, 245, 249);
            btnConfiguracion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnConfiguracion.IconSize = 25;
            btnConfiguracion.ImageAlign = ContentAlignment.MiddleLeft;
            btnConfiguracion.Location = new Point(0, 813);
            btnConfiguracion.Margin = new Padding(3, 4, 3, 4);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Padding = new Padding(17, 0, 0, 0);
            btnConfiguracion.Size = new Size(286, 60);
            btnConfiguracion.TabIndex = 6;
            btnConfiguracion.Text = "Configuración / Precios";
            btnConfiguracion.TextAlign = ContentAlignment.MiddleLeft;
            btnConfiguracion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnConfiguracion.UseVisualStyleBackColor = true;
            btnConfiguracion.Click += BtnConfiguracion_Click;
            // 
            // btnTaxistas
            // 
            btnTaxistas.Cursor = Cursors.Hand;
            btnTaxistas.Dock = DockStyle.Top;
            btnTaxistas.FlatAppearance.BorderSize = 0;
            btnTaxistas.FlatStyle = FlatStyle.Flat;
            btnTaxistas.Font = new Font("Segoe UI Semibold", 10F);
            btnTaxistas.ForeColor = Color.FromArgb(241, 245, 249);
            btnTaxistas.IconChar = FontAwesome.Sharp.IconChar.IdBadge;
            btnTaxistas.IconColor = Color.FromArgb(241, 245, 249);
            btnTaxistas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTaxistas.IconSize = 25;
            btnTaxistas.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaxistas.Location = new Point(0, 753);
            btnTaxistas.Margin = new Padding(3, 4, 3, 4);
            btnTaxistas.Name = "btnTaxistas";
            btnTaxistas.Padding = new Padding(17, 0, 0, 0);
            btnTaxistas.Size = new Size(286, 60);
            btnTaxistas.TabIndex = 3;
            btnTaxistas.Text = "Registrar Taxistas";
            btnTaxistas.TextAlign = ContentAlignment.MiddleLeft;
            btnTaxistas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTaxistas.UseVisualStyleBackColor = true;
            btnTaxistas.Click += BtnTaxistas_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.Dock = DockStyle.Top;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI Semibold", 10F);
            btnUsuarios.ForeColor = Color.FromArgb(241, 245, 249);
            btnUsuarios.IconChar = FontAwesome.Sharp.IconChar.Users;
            btnUsuarios.IconColor = Color.FromArgb(241, 245, 249);
            btnUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUsuarios.IconSize = 25;
            btnUsuarios.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.Location = new Point(0, 633);
            btnUsuarios.Margin = new Padding(3, 4, 3, 4);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Padding = new Padding(17, 0, 0, 0);
            btnUsuarios.Size = new Size(286, 60);
            btnUsuarios.TabIndex = 7;
            btnUsuarios.Text = "Usuarios del Sistema";
            btnUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += BtnUsuario_Click;
            // 
            // btnCierreTurno
            // 
            btnCierreTurno.Cursor = Cursors.Hand;
            btnCierreTurno.Dock = DockStyle.Top;
            btnCierreTurno.FlatAppearance.BorderSize = 0;
            btnCierreTurno.FlatStyle = FlatStyle.Flat;
            btnCierreTurno.Font = new Font("Segoe UI Semibold", 10F);
            btnCierreTurno.ForeColor = Color.FromArgb(241, 245, 249);
            btnCierreTurno.IconChar = FontAwesome.Sharp.IconChar.Lock;
            btnCierreTurno.IconColor = Color.FromArgb(241, 245, 249);
            btnCierreTurno.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCierreTurno.IconSize = 25;
            btnCierreTurno.ImageAlign = ContentAlignment.MiddleLeft;
            btnCierreTurno.Location = new Point(0, 573);
            btnCierreTurno.Margin = new Padding(3, 4, 3, 4);
            btnCierreTurno.Name = "btnCierreTurno";
            btnCierreTurno.Padding = new Padding(17, 0, 0, 0);
            btnCierreTurno.Size = new Size(286, 60);
            btnCierreTurno.TabIndex = 11;
            btnCierreTurno.Text = "Cierre de Turno";
            btnCierreTurno.TextAlign = ContentAlignment.MiddleLeft;
            btnCierreTurno.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCierreTurno.UseVisualStyleBackColor = true;
            btnCierreTurno.Click += BtnCierreTurno_Click;
            // 
            // btnHistorial
            // 
            btnHistorial.Cursor = Cursors.Hand;
            btnHistorial.Dock = DockStyle.Top;
            btnHistorial.FlatAppearance.BorderSize = 0;
            btnHistorial.FlatStyle = FlatStyle.Flat;
            btnHistorial.Font = new Font("Segoe UI Semibold", 10F);
            btnHistorial.ForeColor = Color.FromArgb(241, 245, 249);
            btnHistorial.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            btnHistorial.IconColor = Color.FromArgb(241, 245, 249);
            btnHistorial.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHistorial.IconSize = 25;
            btnHistorial.ImageAlign = ContentAlignment.MiddleLeft;
            btnHistorial.Location = new Point(0, 513);
            btnHistorial.Margin = new Padding(3, 4, 3, 4);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Padding = new Padding(17, 0, 0, 0);
            btnHistorial.Size = new Size(286, 60);
            btnHistorial.TabIndex = 20;
            btnHistorial.Text = "Historial";
            btnHistorial.TextAlign = ContentAlignment.MiddleLeft;
            btnHistorial.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHistorial.UseVisualStyleBackColor = true;
            btnHistorial.Click += BtnHistorial_Click;
            // 
            // btnPaqueteria
            // 
            btnPaqueteria.Cursor = Cursors.Hand;
            btnPaqueteria.Dock = DockStyle.Top;
            btnPaqueteria.FlatAppearance.BorderSize = 0;
            btnPaqueteria.FlatStyle = FlatStyle.Flat;
            btnPaqueteria.Font = new Font("Segoe UI Semibold", 10F);
            btnPaqueteria.ForeColor = Color.FromArgb(241, 245, 249);
            btnPaqueteria.IconChar = FontAwesome.Sharp.IconChar.Box;
            btnPaqueteria.IconColor = Color.FromArgb(241, 245, 249);
            btnPaqueteria.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPaqueteria.IconSize = 25;
            btnPaqueteria.ImageAlign = ContentAlignment.MiddleLeft;
            btnPaqueteria.Location = new Point(0, 453);
            btnPaqueteria.Margin = new Padding(3, 4, 3, 4);
            btnPaqueteria.Name = "btnPaqueteria";
            btnPaqueteria.Padding = new Padding(17, 0, 0, 0);
            btnPaqueteria.Size = new Size(286, 60);
            btnPaqueteria.TabIndex = 19;
            btnPaqueteria.Text = "Paquetería";
            btnPaqueteria.TextAlign = ContentAlignment.MiddleLeft;
            btnPaqueteria.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPaqueteria.UseVisualStyleBackColor = true;
            btnPaqueteria.Click += BtnPaqueteria_Click;
            // 
            // btnTaxisChoferes
            // 
            btnTaxisChoferes.Cursor = Cursors.Hand;
            btnTaxisChoferes.Dock = DockStyle.Top;
            btnTaxisChoferes.FlatAppearance.BorderSize = 0;
            btnTaxisChoferes.FlatStyle = FlatStyle.Flat;
            btnTaxisChoferes.Font = new Font("Segoe UI Semibold", 10F);
            btnTaxisChoferes.ForeColor = Color.FromArgb(241, 245, 249);
            btnTaxisChoferes.IconChar = FontAwesome.Sharp.IconChar.Taxi;
            btnTaxisChoferes.IconColor = Color.FromArgb(241, 245, 249);
            btnTaxisChoferes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTaxisChoferes.IconSize = 25;
            btnTaxisChoferes.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaxisChoferes.Location = new Point(0, 393);
            btnTaxisChoferes.Margin = new Padding(3, 4, 3, 4);
            btnTaxisChoferes.Name = "btnTaxisChoferes";
            btnTaxisChoferes.Padding = new Padding(17, 0, 0, 0);
            btnTaxisChoferes.Size = new Size(286, 60);
            btnTaxisChoferes.TabIndex = 18;
            btnTaxisChoferes.Text = "Taxis/Choferes";
            btnTaxisChoferes.TextAlign = ContentAlignment.MiddleLeft;
            btnTaxisChoferes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTaxisChoferes.UseVisualStyleBackColor = true;
            btnTaxisChoferes.Click += BtnTaxisChoferes_Click;
            // 
            // btnGestionViajes
            // 
            btnGestionViajes.Cursor = Cursors.Hand;
            btnGestionViajes.Dock = DockStyle.Top;
            btnGestionViajes.FlatAppearance.BorderSize = 0;
            btnGestionViajes.FlatStyle = FlatStyle.Flat;
            btnGestionViajes.Font = new Font("Segoe UI Semibold", 10F);
            btnGestionViajes.ForeColor = Color.FromArgb(241, 245, 249);
            btnGestionViajes.IconChar = FontAwesome.Sharp.IconChar.Road;
            btnGestionViajes.IconColor = Color.FromArgb(241, 245, 249);
            btnGestionViajes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnGestionViajes.IconSize = 25;
            btnGestionViajes.ImageAlign = ContentAlignment.MiddleLeft;
            btnGestionViajes.Location = new Point(0, 273);
            btnGestionViajes.Margin = new Padding(3, 4, 3, 4);
            btnGestionViajes.Name = "btnGestionViajes";
            btnGestionViajes.Padding = new Padding(17, 0, 0, 0);
            btnGestionViajes.Size = new Size(286, 60);
            btnGestionViajes.TabIndex = 25;
            btnGestionViajes.Text = "Gestión de Viajes";
            btnGestionViajes.TextAlign = ContentAlignment.MiddleLeft;
            btnGestionViajes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGestionViajes.UseVisualStyleBackColor = true;
            btnGestionViajes.Click += BtnGestionViajes_Click;
            // 

            // btnPasajero
            // 
            btnPasajero.Cursor = Cursors.Hand;
            btnPasajero.Dock = DockStyle.Top;
            btnPasajero.FlatAppearance.BorderSize = 0;
            btnPasajero.FlatStyle = FlatStyle.Flat;
            btnPasajero.Font = new Font("Segoe UI Semibold", 10F);
            btnPasajero.ForeColor = Color.FromArgb(241, 245, 249);
            btnPasajero.IconChar = FontAwesome.Sharp.IconChar.User;
            btnPasajero.IconColor = Color.FromArgb(241, 245, 249);
            btnPasajero.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPasajero.IconSize = 25;
            btnPasajero.ImageAlign = ContentAlignment.MiddleLeft;
            btnPasajero.Location = new Point(0, 213);
            btnPasajero.Margin = new Padding(3, 4, 3, 4);
            btnPasajero.Name = "btnPasajero";
            btnPasajero.Padding = new Padding(17, 0, 0, 0);
            btnPasajero.Size = new Size(286, 60);
            btnPasajero.TabIndex = 15;
            btnPasajero.Text = "Pasajero";
            btnPasajero.TextAlign = ContentAlignment.MiddleLeft;
            btnPasajero.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPasajero.UseVisualStyleBackColor = true;
            btnPasajero.Click += BtnPasajero_Click;
            // 
            // btnInicio
            // 
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.Dock = DockStyle.Top;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI Semibold", 10F);
            btnInicio.ForeColor = Color.FromArgb(241, 245, 249);
            btnInicio.IconChar = FontAwesome.Sharp.IconChar.House;
            btnInicio.IconColor = Color.FromArgb(241, 245, 249);
            btnInicio.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnInicio.IconSize = 25;
            btnInicio.ImageAlign = ContentAlignment.MiddleLeft;
            btnInicio.Location = new Point(0, 153);
            btnInicio.Margin = new Padding(3, 4, 3, 4);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(17, 0, 0, 0);
            btnInicio.Size = new Size(286, 60);
            btnInicio.TabIndex = 10;
            btnInicio.Text = "Inicio (Dashboard)";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += BtnInicio_Click;
            // 
            // btnAdminChoferes
            // 
            btnAdminChoferes.Cursor = Cursors.Hand;
            btnAdminChoferes.Dock = DockStyle.Top;
            btnAdminChoferes.FlatAppearance.BorderSize = 0;
            btnAdminChoferes.FlatStyle = FlatStyle.Flat;
            btnAdminChoferes.Font = new Font("Segoe UI Semibold", 10F);
            btnAdminChoferes.ForeColor = Color.FromArgb(241, 245, 249);
            btnAdminChoferes.IconChar = FontAwesome.Sharp.IconChar.IdBadge;
            btnAdminChoferes.IconColor = Color.FromArgb(241, 245, 249);
            btnAdminChoferes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdminChoferes.IconSize = 25;
            btnAdminChoferes.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminChoferes.Location = new Point(0, 213);
            btnAdminChoferes.Margin = new Padding(3, 4, 3, 4);
            btnAdminChoferes.Name = "btnAdminChoferes";
            btnAdminChoferes.Padding = new Padding(17, 0, 0, 0);
            btnAdminChoferes.Size = new Size(286, 60);
            btnAdminChoferes.TabIndex = 21;
            btnAdminChoferes.Text = "Gestión de Choferes";
            btnAdminChoferes.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminChoferes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminChoferes.UseVisualStyleBackColor = true;
            btnAdminChoferes.Click += BtnAdminChoferes_Click;
            // 
            // btnAdminUnidades
            // 
            btnAdminUnidades.Cursor = Cursors.Hand;
            btnAdminUnidades.Dock = DockStyle.Top;
            btnAdminUnidades.FlatAppearance.BorderSize = 0;
            btnAdminUnidades.FlatStyle = FlatStyle.Flat;
            btnAdminUnidades.Font = new Font("Segoe UI Semibold", 10F);
            btnAdminUnidades.ForeColor = Color.FromArgb(241, 245, 249);
            btnAdminUnidades.IconChar = FontAwesome.Sharp.IconChar.Truck;
            btnAdminUnidades.IconColor = Color.FromArgb(241, 245, 249);
            btnAdminUnidades.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdminUnidades.IconSize = 25;
            btnAdminUnidades.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminUnidades.Location = new Point(0, 273);
            btnAdminUnidades.Margin = new Padding(3, 4, 3, 4);
            btnAdminUnidades.Name = "btnAdminUnidades";
            btnAdminUnidades.Padding = new Padding(17, 0, 0, 0);
            btnAdminUnidades.Size = new Size(286, 60);
            btnAdminUnidades.TabIndex = 22;
            btnAdminUnidades.Text = "Gestión de Unidades";
            btnAdminUnidades.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminUnidades.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminUnidades.UseVisualStyleBackColor = true;
            btnAdminUnidades.Click += BtnAdminUnidades_Click;
            // 
            // btnAdminUsuarios
            // 
            btnAdminUsuarios.Cursor = Cursors.Hand;
            btnAdminUsuarios.Dock = DockStyle.Top;
            btnAdminUsuarios.FlatAppearance.BorderSize = 0;
            btnAdminUsuarios.FlatStyle = FlatStyle.Flat;
            btnAdminUsuarios.Font = new Font("Segoe UI Semibold", 10F);
            btnAdminUsuarios.ForeColor = Color.FromArgb(241, 245, 249);
            btnAdminUsuarios.IconChar = FontAwesome.Sharp.IconChar.Users;
            btnAdminUsuarios.IconColor = Color.FromArgb(241, 245, 249);
            btnAdminUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdminUsuarios.IconSize = 25;
            btnAdminUsuarios.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminUsuarios.Location = new Point(0, 333);
            btnAdminUsuarios.Margin = new Padding(3, 4, 3, 4);
            btnAdminUsuarios.Name = "btnAdminUsuarios";
            btnAdminUsuarios.Padding = new Padding(17, 0, 0, 0);
            btnAdminUsuarios.Size = new Size(286, 60);
            btnAdminUsuarios.TabIndex = 23;
            btnAdminUsuarios.Text = "Gestión de Usuarios";
            btnAdminUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminUsuarios.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminUsuarios.UseVisualStyleBackColor = true;
            btnAdminUsuarios.Click += BtnAdminUsuarios_Click;
            // 
            // btnAdminReportes
            // 
            btnAdminReportes.Cursor = Cursors.Hand;
            btnAdminReportes.Dock = DockStyle.Top;
            btnAdminReportes.FlatAppearance.BorderSize = 0;
            btnAdminReportes.FlatStyle = FlatStyle.Flat;
            btnAdminReportes.Font = new Font("Segoe UI Semibold", 10F);
            btnAdminReportes.ForeColor = Color.FromArgb(241, 245, 249);
            btnAdminReportes.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            btnAdminReportes.IconColor = Color.FromArgb(241, 245, 249);
            btnAdminReportes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdminReportes.IconSize = 25;
            btnAdminReportes.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminReportes.Location = new Point(0, 393);
            btnAdminReportes.Margin = new Padding(3, 4, 3, 4);
            btnAdminReportes.Name = "btnAdminReportes";
            btnAdminReportes.Padding = new Padding(17, 0, 0, 0);
            btnAdminReportes.Size = new Size(286, 60);
            btnAdminReportes.TabIndex = 24;
            btnAdminReportes.Text = "Reportes y Finanzas";
            btnAdminReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminReportes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminReportes.UseVisualStyleBackColor = true;
            btnAdminReportes.Click += BtnAdminReportes_Click;
            // 
            // panelSeparadorMenu
            // 
            panelSeparadorMenu.BackColor = Color.FromArgb(120, 25, 45);
            panelSeparadorMenu.Dock = DockStyle.Top;
            panelSeparadorMenu.Location = new Point(0, 140);
            panelSeparadorMenu.Margin = new Padding(3, 4, 3, 4);
            panelSeparadorMenu.Name = "panelSeparadorMenu";
            panelSeparadorMenu.Size = new Size(286, 13);
            panelSeparadorMenu.TabIndex = 9;
            // 
            // panelInfoUsuario
            // 
            panelInfoUsuario.BackColor = Color.FromArgb(15, 23, 42);
            panelInfoUsuario.Controls.Add(lblRolUsuario);
            panelInfoUsuario.Controls.Add(lblNombreUsuario);
            panelInfoUsuario.Dock = DockStyle.Top;
            panelInfoUsuario.Location = new Point(0, 0);
            panelInfoUsuario.Margin = new Padding(3, 4, 3, 4);
            panelInfoUsuario.Name = "panelInfoUsuario";
            panelInfoUsuario.Size = new Size(286, 140);
            panelInfoUsuario.TabIndex = 1;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblRolUsuario.ForeColor = Color.FromArgb(148, 163, 184);
            lblRolUsuario.Location = new Point(17, 73);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(251, 27);
            lblRolUsuario.TabIndex = 1;
            lblRolUsuario.Text = "Rol: Operador";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNombreUsuario.ForeColor = Color.FromArgb(203, 213, 225);
            lblNombreUsuario.Location = new Point(17, 33);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(251, 33);
            lblNombreUsuario.TabIndex = 0;
            lblNombreUsuario.Text = "Usuario:";
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(255, 180, 180);
            lblLogo.Location = new Point(0, 13);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(286, 80);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "taxiSMG";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(239, 68, 68);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.Dock = DockStyle.Bottom;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            btnCerrarSesion.IconColor = Color.White;
            btnCerrarSesion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCerrarSesion.IconSize = 25;
            btnCerrarSesion.ImageAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.Location = new Point(0, 933);
            btnCerrarSesion.Margin = new Padding(3, 4, 3, 4);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(286, 67);
            btnCerrarSesion.TabIndex = 8;
            btnCerrarSesion.Text = "CERRAR SESIÓN";
            btnCerrarSesion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += BtnCerrarSesion_Click;
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.FromArgb(15, 23, 42);
            panelTopBar.Controls.Add(lblTituloModulo);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(286, 0);
            panelTopBar.Margin = new Padding(3, 4, 3, 4);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(1085, 107);
            panelTopBar.TabIndex = 1;
            // 
            // lblTituloModulo
            // 
            lblTituloModulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloModulo.ForeColor = Color.FromArgb(248, 250, 252);
            lblTituloModulo.Location = new Point(23, 33);
            lblTituloModulo.Name = "lblTituloModulo";
            lblTituloModulo.Size = new Size(1051, 40);
            lblTituloModulo.TabIndex = 0;
            lblTituloModulo.Text = "BIENVENIDO AL PANEL DE CONTROL";
            lblTituloModulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = Color.FromArgb(255, 248, 248);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(286, 107);
            panelContenedor.Margin = new Padding(3, 4, 3, 4);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1085, 893);
            panelContenedor.TabIndex = 2;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 1000);
            Controls.Add(panelContenedor);
            Controls.Add(panelTopBar);
            Controls.Add(panelSidebar);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1255, 918);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "taxiSMG - Sistema de Administración de Taxis";
            panelSidebar.ResumeLayout(false);
            panelInfoUsuario.ResumeLayout(false);
            panelTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
