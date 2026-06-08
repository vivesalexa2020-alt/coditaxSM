namespace TaxisSMG.Vistas
{
    partial class ControlViajes
    {
        private System.ComponentModel.IContainer components = null;

        // Panel izquierdo (lista)
        private System.Windows.Forms.Panel panelIzquierdo;
        private System.Windows.Forms.Panel panelCabeceraLista;
        private System.Windows.Forms.Label lblViajesTitulo;
        private System.Windows.Forms.Button btnNuevoViaje;
        private System.Windows.Forms.Button btnEditarViaje;
        private System.Windows.Forms.Button btnEliminarViaje;
        private System.Windows.Forms.Button btnFiltroHoy;
        private System.Windows.Forms.Button btnFiltroManana;
        private System.Windows.Forms.Button btnFiltroTodos;
        private System.Windows.Forms.Panel panelLineaLista;
        private System.Windows.Forms.DataGridView dgvViajes;

        // Panel derecho (bienvenida + formulario)
        private System.Windows.Forms.Panel panelDerecho;
        private System.Windows.Forms.Panel panelBienvenida;
        private System.Windows.Forms.Label lblBienvenidaIcono;
        private System.Windows.Forms.Label lblBienvenidaTitulo;
        private System.Windows.Forms.Label lblBienvenidaDesc;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.Label lblFolioLabel;
        private System.Windows.Forms.TextBox txtFolio;
        private System.Windows.Forms.Label lblEstadoLabel;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblFechaProgramada;
        private System.Windows.Forms.DateTimePicker dtpFechaProgramada;
        private System.Windows.Forms.Label lblHoraProgramada;
        private System.Windows.Forms.DateTimePicker dtpHoraProgramada;
        private System.Windows.Forms.Label lblTaxistaForm;
        private System.Windows.Forms.ComboBox cmbTaxistasForm;
        private System.Windows.Forms.Label lblVehiculoForm;
        private System.Windows.Forms.ComboBox cmbVehiculosForm;
        private System.Windows.Forms.Label lblRutaFinal;
        private System.Windows.Forms.ComboBox cmbRutaFinal;
        private System.Windows.Forms.Label lblObservacionesGenerales;
        private System.Windows.Forms.TextBox txtObservacionesGenerales;

        // Sección pasajeros
        private System.Windows.Forms.Panel panelTituloPasajeros;
        private System.Windows.Forms.Label lblTituloPasajeros;
        private System.Windows.Forms.Button btnAgregarPasajero;
        private System.Windows.Forms.Button btnQuitarPasajero;
        private System.Windows.Forms.DataGridView dgvPasajeros;

        // Botones del formulario
        private System.Windows.Forms.Panel panelBotonesForm;
        private System.Windows.Forms.Button btnGuardarViaje;
        private System.Windows.Forms.Button btnCancelarForm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panelIzquierdo = new Panel();
            dgvViajes = new DataGridView();
            panelCabeceraLista = new Panel();
            lblViajesTitulo = new Label();
            btnNuevoViaje = new Button();
            btnEditarViaje = new Button();
            btnEliminarViaje = new Button();
            btnFiltroHoy = new Button();
            btnFiltroManana = new Button();
            btnFiltroTodos = new Button();
            panelLineaLista = new Panel();
            panelDerecho = new Panel();
            panelFormViaje = new Panel();
            lblFormTitulo = new Label();
            lblFolioLabel = new Label();
            txtFolio = new TextBox();
            lblEstadoLabel = new Label();
            cmbEstado = new ComboBox();
            lblFechaProgramada = new Label();
            dtpFechaProgramada = new DateTimePicker();
            lblHoraProgramada = new Label();
            dtpHoraProgramada = new DateTimePicker();
            lblTaxistaForm = new Label();
            cmbTaxistasForm = new ComboBox();
            lblVehiculoForm = new Label();
            cmbVehiculosForm = new ComboBox();
            lblRutaFinal = new Label();
            cmbRutaFinal = new ComboBox();
            lblObservacionesGenerales = new Label();
            txtObservacionesGenerales = new TextBox();
            panelTituloPasajeros = new Panel();
            lblTituloPasajeros = new Label();
            btnAgregarPasajero = new Button();
            btnQuitarPasajero = new Button();
            dgvPasajeros = new DataGridView();
            panelBotonesForm = new Panel();
            btnGuardarViaje = new Button();
            btnCancelarForm = new Button();
            panelBienvenida = new Panel();
            lblBienvenidaIcono = new Label();
            lblBienvenidaTitulo = new Label();
            lblBienvenidaDesc = new Label();
            panelIzquierdo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).BeginInit();
            panelCabeceraLista.SuspendLayout();
            panelDerecho.SuspendLayout();
            panelFormViaje.SuspendLayout();
            panelTituloPasajeros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPasajeros).BeginInit();
            panelBotonesForm.SuspendLayout();
            panelBienvenida.SuspendLayout();
            SuspendLayout();
            // 
            // panelIzquierdo
            // 
            panelIzquierdo.BackColor = Color.White;
            panelIzquierdo.Controls.Add(dgvViajes);
            panelIzquierdo.Controls.Add(panelCabeceraLista);
            panelIzquierdo.Dock = DockStyle.Left;
            panelIzquierdo.Location = new Point(0, 0);
            panelIzquierdo.Margin = new Padding(3, 4, 3, 4);
            panelIzquierdo.Name = "panelIzquierdo";
            panelIzquierdo.Size = new Size(423, 933);
            panelIzquierdo.TabIndex = 0;
            // 
            // dgvViajes
            // 
            dgvViajes.AllowUserToAddRows = false;
            dgvViajes.AllowUserToDeleteRows = false;
            dgvViajes.BackgroundColor = Color.White;
            dgvViajes.BorderStyle = BorderStyle.None;
            dgvViajes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dgvViajes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvViajes.ColumnHeadersHeight = 32;
            dgvViajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.75F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(16, 185, 129);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvViajes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvViajes.Dock = DockStyle.Fill;
            dgvViajes.EnableHeadersVisualStyles = false;
            dgvViajes.Location = new Point(0, 121);
            dgvViajes.Margin = new Padding(3, 4, 3, 4);
            dgvViajes.MultiSelect = false;
            dgvViajes.Name = "dgvViajes";
            dgvViajes.ReadOnly = true;
            dgvViajes.RowHeadersVisible = false;
            dgvViajes.RowHeadersWidth = 51;
            dgvViajes.RowTemplate.Height = 34;
            dgvViajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViajes.Size = new Size(423, 812);
            dgvViajes.TabIndex = 1;
            // 
            // panelCabeceraLista
            // 
            panelCabeceraLista.AutoSize = true;
            panelCabeceraLista.BackColor = Color.White;
            panelCabeceraLista.Controls.Add(lblViajesTitulo);
            panelCabeceraLista.Controls.Add(btnNuevoViaje);
            panelCabeceraLista.Controls.Add(btnEditarViaje);
            panelCabeceraLista.Controls.Add(btnEliminarViaje);
            panelCabeceraLista.Controls.Add(btnFiltroHoy);
            panelCabeceraLista.Controls.Add(btnFiltroManana);
            panelCabeceraLista.Controls.Add(btnFiltroTodos);
            panelCabeceraLista.Controls.Add(panelLineaLista);
            panelCabeceraLista.Dock = DockStyle.Top;
            panelCabeceraLista.Location = new Point(0, 0);
            panelCabeceraLista.Margin = new Padding(3, 4, 3, 4);
            panelCabeceraLista.Name = "panelCabeceraLista";
            panelCabeceraLista.Size = new Size(423, 121);
            panelCabeceraLista.TabIndex = 0;
            // 
            // lblViajesTitulo
            // 
            lblViajesTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblViajesTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblViajesTitulo.Location = new Point(14, 19);
            lblViajesTitulo.Name = "lblViajesTitulo";
            lblViajesTitulo.Size = new Size(229, 35);
            lblViajesTitulo.TabIndex = 0;
            lblViajesTitulo.Text = "VIAJES PROGRAMADOS";
            // 
            // btnNuevoViaje
            // 
            btnNuevoViaje.BackColor = Color.FromArgb(16, 185, 129);
            btnNuevoViaje.Cursor = Cursors.Hand;
            btnNuevoViaje.FlatAppearance.BorderSize = 0;
            btnNuevoViaje.FlatStyle = FlatStyle.Flat;
            btnNuevoViaje.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnNuevoViaje.ForeColor = Color.White;
            btnNuevoViaje.Location = new Point(234, 13);
            btnNuevoViaje.Margin = new Padding(3, 4, 3, 4);
            btnNuevoViaje.Name = "btnNuevoViaje";
            btnNuevoViaje.Size = new Size(174, 45);
            btnNuevoViaje.TabIndex = 0;
            btnNuevoViaje.Text = "+ NUEVO VIAJE";
            btnNuevoViaje.UseVisualStyleBackColor = false;
            // 
            // btnEditarViaje
            // 
            btnEditarViaje.BackColor = Color.FromArgb(59, 130, 246);
            btnEditarViaje.Cursor = Cursors.Hand;
            btnEditarViaje.FlatAppearance.BorderSize = 0;
            btnEditarViaje.FlatStyle = FlatStyle.Flat;
            btnEditarViaje.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEditarViaje.ForeColor = Color.White;
            btnEditarViaje.Location = new Point(234, 77);
            btnEditarViaje.Margin = new Padding(3, 4, 3, 4);
            btnEditarViaje.Name = "btnEditarViaje";
            btnEditarViaje.Size = new Size(99, 40);
            btnEditarViaje.TabIndex = 4;
            btnEditarViaje.Text = "✎ EDITAR";
            btnEditarViaje.UseVisualStyleBackColor = false;
            // 
            // btnEliminarViaje
            // 
            btnEliminarViaje.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminarViaje.Cursor = Cursors.Hand;
            btnEliminarViaje.FlatAppearance.BorderSize = 0;
            btnEliminarViaje.FlatStyle = FlatStyle.Flat;
            btnEliminarViaje.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEliminarViaje.ForeColor = Color.White;
            btnEliminarViaje.Location = new Point(339, 77);
            btnEliminarViaje.Margin = new Padding(3, 4, 3, 4);
            btnEliminarViaje.Name = "btnEliminarViaje";
            btnEliminarViaje.Size = new Size(69, 40);
            btnEliminarViaje.TabIndex = 5;
            btnEliminarViaje.Text = "✕";
            btnEliminarViaje.UseVisualStyleBackColor = false;
            // 
            // btnFiltroHoy
            // 
            btnFiltroHoy.BackColor = Color.FromArgb(16, 185, 129);
            btnFiltroHoy.Cursor = Cursors.Hand;
            btnFiltroHoy.FlatAppearance.BorderSize = 0;
            btnFiltroHoy.FlatStyle = FlatStyle.Flat;
            btnFiltroHoy.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnFiltroHoy.ForeColor = Color.White;
            btnFiltroHoy.Location = new Point(14, 77);
            btnFiltroHoy.Margin = new Padding(3, 4, 3, 4);
            btnFiltroHoy.Name = "btnFiltroHoy";
            btnFiltroHoy.Size = new Size(97, 40);
            btnFiltroHoy.TabIndex = 1;
            btnFiltroHoy.Tag = "activo";
            btnFiltroHoy.Text = "HOY";
            btnFiltroHoy.UseVisualStyleBackColor = false;
            // 
            // btnFiltroManana
            // 
            btnFiltroManana.BackColor = Color.FromArgb(241, 245, 249);
            btnFiltroManana.Cursor = Cursors.Hand;
            btnFiltroManana.FlatAppearance.BorderSize = 0;
            btnFiltroManana.FlatStyle = FlatStyle.Flat;
            btnFiltroManana.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnFiltroManana.ForeColor = Color.FromArgb(71, 85, 105);
            btnFiltroManana.Location = new Point(117, 77);
            btnFiltroManana.Margin = new Padding(3, 4, 3, 4);
            btnFiltroManana.Name = "btnFiltroManana";
            btnFiltroManana.Size = new Size(114, 40);
            btnFiltroManana.TabIndex = 2;
            btnFiltroManana.Text = "MAÑANA";
            btnFiltroManana.UseVisualStyleBackColor = false;
            // 
            // btnFiltroTodos
            // 
            btnFiltroTodos.BackColor = Color.FromArgb(241, 245, 249);
            btnFiltroTodos.Cursor = Cursors.Hand;
            btnFiltroTodos.FlatAppearance.BorderSize = 0;
            btnFiltroTodos.FlatStyle = FlatStyle.Flat;
            btnFiltroTodos.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnFiltroTodos.ForeColor = Color.FromArgb(71, 85, 105);
            btnFiltroTodos.Location = new Point(237, 77);
            btnFiltroTodos.Margin = new Padding(3, 4, 3, 4);
            btnFiltroTodos.Name = "btnFiltroTodos";
            btnFiltroTodos.Size = new Size(97, 40);
            btnFiltroTodos.TabIndex = 3;
            btnFiltroTodos.Text = "7 DÍAS";
            btnFiltroTodos.UseVisualStyleBackColor = false;
            // 
            // panelLineaLista
            // 
            panelLineaLista.BackColor = Color.FromArgb(226, 232, 240);
            panelLineaLista.Dock = DockStyle.Bottom;
            panelLineaLista.Location = new Point(0, 120);
            panelLineaLista.Margin = new Padding(3, 4, 3, 4);
            panelLineaLista.Name = "panelLineaLista";
            panelLineaLista.Size = new Size(423, 1);
            panelLineaLista.TabIndex = 4;
            // 
            // panelDerecho
            // 
            panelDerecho.BackColor = Color.FromArgb(248, 250, 252);
            panelDerecho.Controls.Add(panelFormViaje);
            panelDerecho.Controls.Add(panelBienvenida);
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Location = new Point(423, 0);
            panelDerecho.Margin = new Padding(3, 4, 3, 4);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Size = new Size(606, 933);
            panelDerecho.TabIndex = 1;
            // 
            // panelFormViaje
            // 
            panelFormViaje.AutoScroll = true;
            panelFormViaje.AutoSize = true;
            panelFormViaje.BackColor = Color.White;
            panelFormViaje.Controls.Add(lblFormTitulo);
            panelFormViaje.Controls.Add(lblFolioLabel);
            panelFormViaje.Controls.Add(txtFolio);
            panelFormViaje.Controls.Add(lblEstadoLabel);
            panelFormViaje.Controls.Add(cmbEstado);
            panelFormViaje.Controls.Add(lblFechaProgramada);
            panelFormViaje.Controls.Add(dtpFechaProgramada);
            panelFormViaje.Controls.Add(lblHoraProgramada);
            panelFormViaje.Controls.Add(dtpHoraProgramada);
            panelFormViaje.Controls.Add(lblTaxistaForm);
            panelFormViaje.Controls.Add(cmbTaxistasForm);
            panelFormViaje.Controls.Add(lblVehiculoForm);
            panelFormViaje.Controls.Add(cmbVehiculosForm);
            panelFormViaje.Controls.Add(lblRutaFinal);
            panelFormViaje.Controls.Add(cmbRutaFinal);
            panelFormViaje.Controls.Add(lblObservacionesGenerales);
            panelFormViaje.Controls.Add(txtObservacionesGenerales);
            panelFormViaje.Controls.Add(panelTituloPasajeros);
            panelFormViaje.Controls.Add(dgvPasajeros);
            panelFormViaje.Controls.Add(panelBotonesForm);
            panelFormViaje.Dock = DockStyle.Fill;
            panelFormViaje.Location = new Point(0, 0);
            panelFormViaje.Margin = new Padding(3, 4, 3, 4);
            panelFormViaje.Name = "panelFormViaje";
            panelFormViaje.Padding = new Padding(0, 0, 9, 0);
            panelFormViaje.Size = new Size(606, 933);
            panelFormViaje.TabIndex = 0;
            panelFormViaje.Visible = false;
            // 
            // lblFormTitulo
            // 
            lblFormTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitulo.Location = new Point(21, 20);
            lblFormTitulo.Name = "lblFormTitulo";
            lblFormTitulo.Size = new Size(560, 43);
            lblFormTitulo.TabIndex = 0;
            lblFormTitulo.Text = "REGISTRO DE VIAJE";
            // 
            // lblFolioLabel
            // 
            lblFolioLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFolioLabel.ForeColor = Color.FromArgb(71, 85, 105);
            lblFolioLabel.Location = new Point(21, 76);
            lblFolioLabel.Name = "lblFolioLabel";
            lblFolioLabel.Size = new Size(194, 24);
            lblFolioLabel.TabIndex = 1;
            lblFolioLabel.Text = "Folio (automático)";
            // 
            // txtFolio
            // 
            txtFolio.BackColor = Color.FromArgb(241, 245, 249);
            txtFolio.BorderStyle = BorderStyle.FixedSingle;
            txtFolio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtFolio.ForeColor = Color.FromArgb(16, 185, 129);
            txtFolio.Location = new Point(21, 104);
            txtFolio.Margin = new Padding(3, 4, 3, 4);
            txtFolio.Name = "txtFolio";
            txtFolio.ReadOnly = true;
            txtFolio.Size = new Size(200, 30);
            txtFolio.TabIndex = 2;
            txtFolio.TabStop = false;
            // 
            // lblEstadoLabel
            // 
            lblEstadoLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEstadoLabel.ForeColor = Color.FromArgb(71, 85, 105);
            lblEstadoLabel.Location = new Point(240, 76);
            lblEstadoLabel.Name = "lblEstadoLabel";
            lblEstadoLabel.Size = new Size(114, 24);
            lblEstadoLabel.TabIndex = 3;
            lblEstadoLabel.Text = "Estado";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 10F);
            cmbEstado.Items.AddRange(new object[] { "Programado", "En Curso", "Completado", "Cancelado" });
            cmbEstado.Location = new Point(240, 104);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(340, 31);
            cmbEstado.TabIndex = 4;
            // 
            // lblFechaProgramada
            // 
            lblFechaProgramada.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFechaProgramada.ForeColor = Color.FromArgb(71, 85, 105);
            lblFechaProgramada.Location = new Point(21, 155);
            lblFechaProgramada.Name = "lblFechaProgramada";
            lblFechaProgramada.Size = new Size(229, 24);
            lblFechaProgramada.TabIndex = 5;
            lblFechaProgramada.Text = "Fecha Programada del Viaje";
            // 
            // dtpFechaProgramada
            // 
            dtpFechaProgramada.Font = new Font("Segoe UI", 10F);
            dtpFechaProgramada.Format = DateTimePickerFormat.Short;
            dtpFechaProgramada.Location = new Point(21, 183);
            dtpFechaProgramada.Margin = new Padding(3, 4, 3, 4);
            dtpFechaProgramada.Name = "dtpFechaProgramada";
            dtpFechaProgramada.Size = new Size(222, 30);
            dtpFechaProgramada.TabIndex = 6;
            // 
            // lblHoraProgramada
            // 
            lblHoraProgramada.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHoraProgramada.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraProgramada.Location = new Point(251, 155);
            lblHoraProgramada.Name = "lblHoraProgramada";
            lblHoraProgramada.Size = new Size(232, 24);
            lblHoraProgramada.TabIndex = 7;
            lblHoraProgramada.Text = "Hora Programada";
            lblHoraProgramada.Click += lblHoraProgramada_Click;
            // 
            // dtpHoraProgramada
            // 
            dtpHoraProgramada.Font = new Font("Segoe UI", 10F);
            dtpHoraProgramada.Format = DateTimePickerFormat.Time;
            dtpHoraProgramada.Location = new Point(251, 183);
            dtpHoraProgramada.Margin = new Padding(3, 4, 3, 4);
            dtpHoraProgramada.Name = "dtpHoraProgramada";
            dtpHoraProgramada.ShowUpDown = true;
            dtpHoraProgramada.Size = new Size(331, 30);
            dtpHoraProgramada.TabIndex = 8;
            // 
            // lblTaxistaForm
            // 
            lblTaxistaForm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTaxistaForm.ForeColor = Color.FromArgb(71, 85, 105);
            lblTaxistaForm.Location = new Point(21, 233);
            lblTaxistaForm.Name = "lblTaxistaForm";
            lblTaxistaForm.Size = new Size(560, 24);
            lblTaxistaForm.TabIndex = 9;
            lblTaxistaForm.Text = "Taxista";
            // 
            // cmbTaxistasForm
            // 
            cmbTaxistasForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaxistasForm.FlatStyle = FlatStyle.Flat;
            cmbTaxistasForm.Font = new Font("Segoe UI", 10F);
            cmbTaxistasForm.Location = new Point(21, 261);
            cmbTaxistasForm.Margin = new Padding(3, 4, 3, 4);
            cmbTaxistasForm.Name = "cmbTaxistasForm";
            cmbTaxistasForm.Size = new Size(559, 31);
            cmbTaxistasForm.TabIndex = 10;
            // 
            // lblVehiculoForm
            // 
            lblVehiculoForm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblVehiculoForm.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehiculoForm.Location = new Point(21, 312);
            lblVehiculoForm.Name = "lblVehiculoForm";
            lblVehiculoForm.Size = new Size(560, 24);
            lblVehiculoForm.TabIndex = 11;
            lblVehiculoForm.Text = "Unidad / Vehículo";
            // 
            // cmbVehiculosForm
            // 
            cmbVehiculosForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculosForm.FlatStyle = FlatStyle.Flat;
            cmbVehiculosForm.Font = new Font("Segoe UI", 10F);
            cmbVehiculosForm.Location = new Point(21, 340);
            cmbVehiculosForm.Margin = new Padding(3, 4, 3, 4);
            cmbVehiculosForm.Name = "cmbVehiculosForm";
            cmbVehiculosForm.Size = new Size(559, 31);
            cmbVehiculosForm.TabIndex = 12;
            // 
            // lblRutaFinal
            // 
            lblRutaFinal.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRutaFinal.ForeColor = Color.FromArgb(71, 85, 105);
            lblRutaFinal.Location = new Point(21, 391);
            lblRutaFinal.Name = "lblRutaFinal";
            lblRutaFinal.Size = new Size(560, 24);
            lblRutaFinal.TabIndex = 13;
            lblRutaFinal.Text = "Ruta Destino Final (Punto B del Chofer)";
            // 
            // cmbRutaFinal
            // 
            cmbRutaFinal.FlatStyle = FlatStyle.Flat;
            cmbRutaFinal.Font = new Font("Segoe UI", 10F);
            cmbRutaFinal.Location = new Point(21, 419);
            cmbRutaFinal.Margin = new Padding(3, 4, 3, 4);
            cmbRutaFinal.Name = "cmbRutaFinal";
            cmbRutaFinal.Size = new Size(559, 31);
            cmbRutaFinal.TabIndex = 14;
            // 
            // lblObservacionesGenerales
            // 
            lblObservacionesGenerales.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblObservacionesGenerales.ForeColor = Color.FromArgb(71, 85, 105);
            lblObservacionesGenerales.Location = new Point(21, 469);
            lblObservacionesGenerales.Name = "lblObservacionesGenerales";
            lblObservacionesGenerales.Size = new Size(560, 24);
            lblObservacionesGenerales.TabIndex = 15;
            lblObservacionesGenerales.Text = "Observaciones Generales del Viaje";
            // 
            // txtObservacionesGenerales
            // 
            txtObservacionesGenerales.BackColor = Color.FromArgb(248, 250, 252);
            txtObservacionesGenerales.BorderStyle = BorderStyle.FixedSingle;
            txtObservacionesGenerales.Font = new Font("Segoe UI", 9.5F);
            txtObservacionesGenerales.Location = new Point(21, 497);
            txtObservacionesGenerales.Margin = new Padding(3, 4, 3, 4);
            txtObservacionesGenerales.Multiline = true;
            txtObservacionesGenerales.Name = "txtObservacionesGenerales";
            txtObservacionesGenerales.ScrollBars = ScrollBars.Vertical;
            txtObservacionesGenerales.Size = new Size(560, 73);
            txtObservacionesGenerales.TabIndex = 16;
            // 
            // panelTituloPasajeros
            // 
            panelTituloPasajeros.BackColor = Color.FromArgb(248, 250, 252);
            panelTituloPasajeros.Controls.Add(lblTituloPasajeros);
            panelTituloPasajeros.Controls.Add(btnAgregarPasajero);
            panelTituloPasajeros.Controls.Add(btnQuitarPasajero);
            panelTituloPasajeros.Location = new Point(21, 584);
            panelTituloPasajeros.Margin = new Padding(3, 4, 3, 4);
            panelTituloPasajeros.Name = "panelTituloPasajeros";
            panelTituloPasajeros.Size = new Size(560, 56);
            panelTituloPasajeros.TabIndex = 17;
            // 
            // lblTituloPasajeros
            // 
            lblTituloPasajeros.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloPasajeros.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloPasajeros.Location = new Point(0, 13);
            lblTituloPasajeros.Name = "lblTituloPasajeros";
            lblTituloPasajeros.Size = new Size(229, 29);
            lblTituloPasajeros.TabIndex = 0;
            lblTituloPasajeros.Text = "\U0001f9cd PASAJEROS DEL VIAJE";
            // 
            // btnAgregarPasajero
            // 
            btnAgregarPasajero.BackColor = Color.FromArgb(59, 130, 246);
            btnAgregarPasajero.Cursor = Cursors.Hand;
            btnAgregarPasajero.FlatAppearance.BorderSize = 0;
            btnAgregarPasajero.FlatStyle = FlatStyle.Flat;
            btnAgregarPasajero.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnAgregarPasajero.ForeColor = Color.White;
            btnAgregarPasajero.Location = new Point(331, 8);
            btnAgregarPasajero.Margin = new Padding(3, 4, 3, 4);
            btnAgregarPasajero.Name = "btnAgregarPasajero";
            btnAgregarPasajero.Size = new Size(109, 37);
            btnAgregarPasajero.TabIndex = 1;
            btnAgregarPasajero.Text = "+ AGREGAR";
            btnAgregarPasajero.UseVisualStyleBackColor = false;
            // 
            // btnQuitarPasajero
            // 
            btnQuitarPasajero.BackColor = Color.FromArgb(239, 68, 68);
            btnQuitarPasajero.Cursor = Cursors.Hand;
            btnQuitarPasajero.FlatAppearance.BorderSize = 0;
            btnQuitarPasajero.FlatStyle = FlatStyle.Flat;
            btnQuitarPasajero.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnQuitarPasajero.ForeColor = Color.White;
            btnQuitarPasajero.Location = new Point(446, 8);
            btnQuitarPasajero.Margin = new Padding(3, 4, 3, 4);
            btnQuitarPasajero.Name = "btnQuitarPasajero";
            btnQuitarPasajero.Size = new Size(109, 37);
            btnQuitarPasajero.TabIndex = 2;
            btnQuitarPasajero.Text = "✕ QUITAR";
            btnQuitarPasajero.UseVisualStyleBackColor = false;
            // 
            // dgvPasajeros
            // 
            dgvPasajeros.BackgroundColor = Color.White;
            dgvPasajeros.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dgvPasajeros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvPasajeros.ColumnHeadersHeight = 30;
            dgvPasajeros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8.75F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(59, 130, 246);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvPasajeros.DefaultCellStyle = dataGridViewCellStyle4;
            dgvPasajeros.EnableHeadersVisualStyles = false;
            dgvPasajeros.Location = new Point(21, 644);
            dgvPasajeros.Margin = new Padding(3, 4, 3, 4);
            dgvPasajeros.MultiSelect = false;
            dgvPasajeros.Name = "dgvPasajeros";
            dgvPasajeros.RowHeadersVisible = false;
            dgvPasajeros.RowHeadersWidth = 51;
            dgvPasajeros.RowTemplate.Height = 30;
            dgvPasajeros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPasajeros.Size = new Size(560, 247);
            dgvPasajeros.TabIndex = 10;
            // 
            // panelBotonesForm
            // 
            panelBotonesForm.BackColor = Color.White;
            panelBotonesForm.Controls.Add(btnGuardarViaje);
            panelBotonesForm.Controls.Add(btnCancelarForm);
            panelBotonesForm.Location = new Point(21, 904);
            panelBotonesForm.Margin = new Padding(3, 4, 3, 4);
            panelBotonesForm.Name = "panelBotonesForm";
            panelBotonesForm.Size = new Size(560, 73);
            panelBotonesForm.TabIndex = 18;
            // 
            // btnGuardarViaje
            // 
            btnGuardarViaje.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardarViaje.Cursor = Cursors.Hand;
            btnGuardarViaje.FlatAppearance.BorderSize = 0;
            btnGuardarViaje.FlatStyle = FlatStyle.Flat;
            btnGuardarViaje.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardarViaje.ForeColor = Color.White;
            btnGuardarViaje.Location = new Point(297, 11);
            btnGuardarViaje.Margin = new Padding(3, 4, 3, 4);
            btnGuardarViaje.Name = "btnGuardarViaje";
            btnGuardarViaje.Size = new Size(263, 51);
            btnGuardarViaje.TabIndex = 0;
            btnGuardarViaje.Text = "✓  GUARDAR VIAJE";
            btnGuardarViaje.UseVisualStyleBackColor = false;
            // 
            // btnCancelarForm
            // 
            btnCancelarForm.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelarForm.Cursor = Cursors.Hand;
            btnCancelarForm.FlatAppearance.BorderSize = 0;
            btnCancelarForm.FlatStyle = FlatStyle.Flat;
            btnCancelarForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelarForm.ForeColor = Color.White;
            btnCancelarForm.Location = new Point(0, 11);
            btnCancelarForm.Margin = new Padding(3, 4, 3, 4);
            btnCancelarForm.Name = "btnCancelarForm";
            btnCancelarForm.Size = new Size(286, 51);
            btnCancelarForm.TabIndex = 1;
            btnCancelarForm.Text = "✕  CANCELAR";
            btnCancelarForm.UseVisualStyleBackColor = false;
            // 
            // panelBienvenida
            // 
            panelBienvenida.Controls.Add(lblBienvenidaIcono);
            panelBienvenida.Controls.Add(lblBienvenidaTitulo);
            panelBienvenida.Controls.Add(lblBienvenidaDesc);
            panelBienvenida.Dock = DockStyle.Fill;
            panelBienvenida.Location = new Point(0, 0);
            panelBienvenida.Margin = new Padding(3, 4, 3, 4);
            panelBienvenida.Name = "panelBienvenida";
            panelBienvenida.Size = new Size(606, 933);
            panelBienvenida.TabIndex = 1;
            // 
            // lblBienvenidaIcono
            // 
            lblBienvenidaIcono.Font = new Font("Segoe UI Emoji", 40F);
            lblBienvenidaIcono.ForeColor = Color.FromArgb(16, 185, 129);
            lblBienvenidaIcono.Location = new Point(0, 213);
            lblBienvenidaIcono.Name = "lblBienvenidaIcono";
            lblBienvenidaIcono.Size = new Size(606, 107);
            lblBienvenidaIcono.TabIndex = 0;
            lblBienvenidaIcono.Text = "🚕";
            lblBienvenidaIcono.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBienvenidaTitulo
            // 
            lblBienvenidaTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBienvenidaTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblBienvenidaTitulo.Location = new Point(0, 340);
            lblBienvenidaTitulo.Name = "lblBienvenidaTitulo";
            lblBienvenidaTitulo.Size = new Size(606, 53);
            lblBienvenidaTitulo.TabIndex = 1;
            lblBienvenidaTitulo.Text = "Módulo de Viajes";
            lblBienvenidaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBienvenidaDesc
            // 
            lblBienvenidaDesc.Font = new Font("Segoe UI", 10F);
            lblBienvenidaDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblBienvenidaDesc.Location = new Point(0, 407);
            lblBienvenidaDesc.Name = "lblBienvenidaDesc";
            lblBienvenidaDesc.Size = new Size(606, 40);
            lblBienvenidaDesc.TabIndex = 2;
            lblBienvenidaDesc.Text = "← Seleccione un viaje o presione «+ NUEVO VIAJE»";
            lblBienvenidaDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ControlViajes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panelDerecho);
            Controls.Add(panelIzquierdo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ControlViajes";
            Size = new Size(1029, 933);
            panelIzquierdo.ResumeLayout(false);
            panelIzquierdo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).EndInit();
            panelCabeceraLista.ResumeLayout(false);
            panelDerecho.ResumeLayout(false);
            panelDerecho.PerformLayout();
            panelFormViaje.ResumeLayout(false);
            panelFormViaje.PerformLayout();
            panelTituloPasajeros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPasajeros).EndInit();
            panelBotonesForm.ResumeLayout(false);
            panelBienvenida.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public Panel panelFormViaje;
    }
}
