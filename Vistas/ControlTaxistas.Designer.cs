namespace TaxisSMG.Vistas
{
    partial class ControlTaxistas
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.TextBox txtRFC;
        private System.Windows.Forms.Label lblLicencia;
        private System.Windows.Forms.TextBox txtLicencia;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label lblVencLicencia;
        private System.Windows.Forms.DateTimePicker dtpVencLicencia;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblNumeroEmergencia;
        private System.Windows.Forms.TextBox txtNumeroEmergencia;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.Button btnCargarFoto;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnDarDeBaja;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.DataGridView dgvTaxistas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dgvStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvStyle2 = new DataGridViewCellStyle();
            panelForm = new Panel();
            btnCancelar = new Button();
            btnDarDeBaja = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnCargarFoto = new Button();
            picFoto = new PictureBox();
            lblFoto = new Label();
            txtNumeroEmergencia = new TextBox();
            lblNumeroEmergencia = new Label();
            chkActivo = new CheckBox();
            dtpVencLicencia = new DateTimePicker();
            lblVencLicencia = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            lblFechaNacimiento = new Label();
            txtLicencia = new TextBox();
            lblLicencia = new Label();
            txtRFC = new TextBox();
            lblRFC = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtDireccion = new TextBox();
            lblDireccion = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblFormTitulo = new Label();
            panelGrid = new Panel();
            dgvTaxistas = new DataGridView();
            txtBuscar = new TextBox();
            btnActualizar = new Button();
            lblGridTitulo = new Label();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaxistas).BeginInit();
            SuspendLayout();
            //
            // panelForm
            //
            panelForm.AutoScroll = true;
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(btnCancelar);
            panelForm.Controls.Add(btnDarDeBaja);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnNuevo);
            panelForm.Controls.Add(btnCargarFoto);
            panelForm.Controls.Add(picFoto);
            panelForm.Controls.Add(lblFoto);
            panelForm.Controls.Add(txtNumeroEmergencia);
            panelForm.Controls.Add(lblNumeroEmergencia);
            panelForm.Controls.Add(chkActivo);
            panelForm.Controls.Add(dtpVencLicencia);
            panelForm.Controls.Add(lblVencLicencia);
            panelForm.Controls.Add(dtpFechaNacimiento);
            panelForm.Controls.Add(lblFechaNacimiento);
            panelForm.Controls.Add(txtLicencia);
            panelForm.Controls.Add(lblLicencia);
            panelForm.Controls.Add(txtRFC);
            panelForm.Controls.Add(lblRFC);
            panelForm.Controls.Add(txtTelefono);
            panelForm.Controls.Add(lblTelefono);
            panelForm.Controls.Add(txtDireccion);
            panelForm.Controls.Add(lblDireccion);
            panelForm.Controls.Add(txtApellidos);
            panelForm.Controls.Add(lblApellidos);
            panelForm.Controls.Add(txtNombre);
            panelForm.Controls.Add(lblNombre);
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Dock = DockStyle.Left;
            panelForm.Location = new Point(0, 0);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(340, 640);
            panelForm.TabIndex = 0;
            //
            // lblFormTitulo
            //
            lblFormTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitulo.Location = new Point(16, 16);
            lblFormTitulo.Name = "lblFormTitulo";
            lblFormTitulo.Size = new Size(308, 28);
            lblFormTitulo.TabIndex = 0;
            lblFormTitulo.Text = "DATOS DEL CHOFER";
            //
            // lblNombre
            //
            lblNombre.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(71, 85, 105);
            lblNombre.Location = new Point(16, 52);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(140, 18);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre *";
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.FromArgb(248, 250, 252);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.ForeColor = Color.FromArgb(15, 23, 42);
            txtNombre.Location = new Point(16, 72);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(145, 25);
            txtNombre.TabIndex = 2;
            //
            // lblApellidos
            //
            lblApellidos.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblApellidos.ForeColor = Color.FromArgb(71, 85, 105);
            lblApellidos.Location = new Point(175, 52);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(149, 18);
            lblApellidos.TabIndex = 3;
            lblApellidos.Text = "Apellidos *";
            //
            // txtApellidos
            //
            txtApellidos.BackColor = Color.FromArgb(248, 250, 252);
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Font = new Font("Segoe UI", 10F);
            txtApellidos.ForeColor = Color.FromArgb(15, 23, 42);
            txtApellidos.Location = new Point(175, 72);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(149, 25);
            txtApellidos.TabIndex = 4;
            //
            // lblDireccion
            //
            lblDireccion.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDireccion.ForeColor = Color.FromArgb(71, 85, 105);
            lblDireccion.Location = new Point(16, 108);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(308, 18);
            lblDireccion.TabIndex = 5;
            lblDireccion.Text = "Dirección";
            //
            // txtDireccion
            //
            txtDireccion.BackColor = Color.FromArgb(248, 250, 252);
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Font = new Font("Segoe UI", 10F);
            txtDireccion.ForeColor = Color.FromArgb(15, 23, 42);
            txtDireccion.Location = new Point(16, 128);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(308, 25);
            txtDireccion.TabIndex = 6;
            //
            // lblTelefono
            //
            lblTelefono.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(71, 85, 105);
            lblTelefono.Location = new Point(16, 164);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(308, 18);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Teléfono *";
            //
            // txtTelefono
            //
            txtTelefono.BackColor = Color.FromArgb(248, 250, 252);
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.ForeColor = Color.FromArgb(15, 23, 42);
            txtTelefono.Location = new Point(16, 184);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(308, 25);
            txtTelefono.TabIndex = 8;
            //
            // lblRFC
            //
            lblRFC.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRFC.ForeColor = Color.FromArgb(71, 85, 105);
            lblRFC.Location = new Point(16, 220);
            lblRFC.Name = "lblRFC";
            lblRFC.Size = new Size(308, 18);
            lblRFC.TabIndex = 9;
            lblRFC.Text = "RFC";
            //
            // txtRFC
            //
            txtRFC.BackColor = Color.FromArgb(248, 250, 252);
            txtRFC.BorderStyle = BorderStyle.FixedSingle;
            txtRFC.Font = new Font("Segoe UI", 10F);
            txtRFC.ForeColor = Color.FromArgb(15, 23, 42);
            txtRFC.Location = new Point(16, 240);
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(308, 25);
            txtRFC.TabIndex = 10;
            //
            // lblLicencia
            //
            lblLicencia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLicencia.ForeColor = Color.FromArgb(71, 85, 105);
            lblLicencia.Location = new Point(16, 276);
            lblLicencia.Name = "lblLicencia";
            lblLicencia.Size = new Size(308, 18);
            lblLicencia.TabIndex = 11;
            lblLicencia.Text = "Número de Licencia *";
            //
            // txtLicencia
            //
            txtLicencia.BackColor = Color.FromArgb(248, 250, 252);
            txtLicencia.BorderStyle = BorderStyle.FixedSingle;
            txtLicencia.Font = new Font("Segoe UI", 10F);
            txtLicencia.ForeColor = Color.FromArgb(15, 23, 42);
            txtLicencia.Location = new Point(16, 296);
            txtLicencia.Name = "txtLicencia";
            txtLicencia.Size = new Size(308, 25);
            txtLicencia.TabIndex = 12;
            //
            // lblFechaNacimiento
            //
            lblFechaNacimiento.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFechaNacimiento.ForeColor = Color.FromArgb(71, 85, 105);
            lblFechaNacimiento.Location = new Point(16, 332);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(200, 18);
            lblFechaNacimiento.TabIndex = 13;
            lblFechaNacimiento.Text = "Fecha de Nacimiento";
            //
            // dtpFechaNacimiento
            //
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Font = new Font("Segoe UI", 10F);
            dtpFechaNacimiento.Location = new Point(16, 352);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.ShowCheckBox = true;
            dtpFechaNacimiento.Size = new Size(145, 25);
            dtpFechaNacimiento.TabIndex = 14;
            dtpFechaNacimiento.Checked = false;
            dtpFechaNacimiento.ValueChanged += (s, e) => { if (dtpFechaNacimiento.Checked == false) dtpFechaNacimiento.Checked = true; };
            //
            // lblVencLicencia
            //
            lblVencLicencia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblVencLicencia.ForeColor = Color.FromArgb(71, 85, 105);
            lblVencLicencia.Location = new Point(16, 388);
            lblVencLicencia.Name = "lblVencLicencia";
            lblVencLicencia.Size = new Size(200, 18);
            lblVencLicencia.TabIndex = 15;
            lblVencLicencia.Text = "Vencimiento de Licencia";
            //
            // dtpVencLicencia
            //
            dtpVencLicencia.Format = DateTimePickerFormat.Short;
            dtpVencLicencia.Font = new Font("Segoe UI", 10F);
            dtpVencLicencia.Location = new Point(16, 408);
            dtpVencLicencia.Name = "dtpVencLicencia";
            dtpVencLicencia.ShowCheckBox = true;
            dtpVencLicencia.Size = new Size(145, 25);
            dtpVencLicencia.TabIndex = 16;
            dtpVencLicencia.Checked = false;
            dtpVencLicencia.ValueChanged += (s, e) => { if (dtpVencLicencia.Checked == false) dtpVencLicencia.Checked = true; };
            //
            // chkActivo
            //
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            chkActivo.ForeColor = Color.FromArgb(71, 85, 105);
            chkActivo.Location = new Point(175, 406);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(149, 28);
            chkActivo.TabIndex = 17;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            //
            // lblNumeroEmergencia
            //
            lblNumeroEmergencia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNumeroEmergencia.ForeColor = Color.FromArgb(71, 85, 105);
            lblNumeroEmergencia.Location = new Point(16, 444);
            lblNumeroEmergencia.Name = "lblNumeroEmergencia";
            lblNumeroEmergencia.Size = new Size(308, 18);
            lblNumeroEmergencia.TabIndex = 18;
            lblNumeroEmergencia.Text = "Número de Emergencia";
            //
            // txtNumeroEmergencia
            //
            txtNumeroEmergencia.BackColor = Color.FromArgb(248, 250, 252);
            txtNumeroEmergencia.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroEmergencia.Font = new Font("Segoe UI", 10F);
            txtNumeroEmergencia.ForeColor = Color.FromArgb(15, 23, 42);
            txtNumeroEmergencia.Location = new Point(16, 464);
            txtNumeroEmergencia.Name = "txtNumeroEmergencia";
            txtNumeroEmergencia.Size = new Size(308, 25);
            txtNumeroEmergencia.TabIndex = 19;
            //
            // lblFoto
            //
            lblFoto.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFoto.ForeColor = Color.FromArgb(71, 85, 105);
            lblFoto.Location = new Point(16, 500);
            lblFoto.Name = "lblFoto";
            lblFoto.Size = new Size(100, 18);
            lblFoto.TabIndex = 20;
            lblFoto.Text = "Fotografía";
            //
            // picFoto
            //
            picFoto.BackColor = Color.FromArgb(241, 245, 249);
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.Location = new Point(16, 520);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(100, 100);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabIndex = 21;
            picFoto.TabStop = false;
            //
            // btnCargarFoto
            //
            btnCargarFoto.BackColor = Color.FromArgb(241, 245, 249);
            btnCargarFoto.Cursor = Cursors.Hand;
            btnCargarFoto.FlatAppearance.BorderSize = 0;
            btnCargarFoto.FlatStyle = FlatStyle.Flat;
            btnCargarFoto.Font = new Font("Segoe UI", 9F);
            btnCargarFoto.ForeColor = Color.FromArgb(71, 85, 105);
            btnCargarFoto.Location = new Point(130, 563);
            btnCargarFoto.Name = "btnCargarFoto";
            btnCargarFoto.Size = new Size(100, 28);
            btnCargarFoto.TabIndex = 22;
            btnCargarFoto.Text = "Cargar Foto";
            btnCargarFoto.UseVisualStyleBackColor = false;
            btnCargarFoto.Click += BtnCargarFoto_Click;
            //
            // btnNuevo
            //
            btnNuevo.BackColor = Color.FromArgb(59, 130, 246);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(16, 640);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(145, 38);
            btnNuevo.TabIndex = 23;
            btnNuevo.Text = "NUEVO CHOFER";
            btnNuevo.UseVisualStyleBackColor = false;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(175, 640);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(149, 38);
            btnGuardar.TabIndex = 24;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            //
            // btnDarDeBaja
            //
            btnDarDeBaja.BackColor = Color.FromArgb(239, 68, 68);
            btnDarDeBaja.Cursor = Cursors.Hand;
            btnDarDeBaja.FlatAppearance.BorderSize = 0;
            btnDarDeBaja.FlatStyle = FlatStyle.Flat;
            btnDarDeBaja.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDarDeBaja.ForeColor = Color.White;
            btnDarDeBaja.Location = new Point(16, 690);
            btnDarDeBaja.Name = "btnDarDeBaja";
            btnDarDeBaja.Size = new Size(308, 38);
            btnDarDeBaja.TabIndex = 25;
            btnDarDeBaja.Text = "DAR DE BAJA";
            btnDarDeBaja.UseVisualStyleBackColor = false;
            //
            // btnCancelar
            //
            btnCancelar.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(16, 740);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(308, 38);
            btnCancelar.TabIndex = 26;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            //
            // panelGrid
            //
            panelGrid.Controls.Add(dgvTaxistas);
            panelGrid.Controls.Add(txtBuscar);
            panelGrid.Controls.Add(btnActualizar);
            panelGrid.Controls.Add(lblGridTitulo);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(340, 0);
            panelGrid.Name = "panelGrid";
            panelGrid.Padding = new Padding(15);
            panelGrid.Size = new Size(560, 640);
            panelGrid.TabIndex = 1;
            //
            // lblGridTitulo
            //
            lblGridTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGridTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblGridTitulo.Location = new Point(15, 15);
            lblGridTitulo.Name = "lblGridTitulo";
            lblGridTitulo.Size = new Size(530, 28);
            lblGridTitulo.TabIndex = 0;
            lblGridTitulo.Text = "Lista Completa de Choferes";
            //
            // txtBuscar
            //
            txtBuscar.BackColor = Color.FromArgb(241, 245, 249);
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.ForeColor = Color.FromArgb(100, 116, 139);
            txtBuscar.Location = new Point(15, 48);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(465, 25);
            txtBuscar.TabIndex = 1;
            txtBuscar.Text = "Buscar por nombre o teléfono...";
            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            //
            // btnActualizar
            //
            btnActualizar.BackColor = Color.FromArgb(59, 130, 246);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(485, 48);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(60, 25);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "↻";
            btnActualizar.UseVisualStyleBackColor = false;
            //
            // dgvTaxistas
            //
            dgvTaxistas.AllowUserToAddRows = false;
            dgvTaxistas.AllowUserToDeleteRows = false;
            dgvTaxistas.BackgroundColor = Color.White;
            dgvTaxistas.BorderStyle = BorderStyle.None;
            dgvTaxistas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dgvStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dgvStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dgvStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvStyle1.SelectionForeColor = SystemColors.HighlightText;
            dgvStyle1.WrapMode = DataGridViewTriState.True;
            dgvTaxistas.ColumnHeadersDefaultCellStyle = dgvStyle1;
            dgvTaxistas.ColumnHeadersHeight = 35;
            dgvTaxistas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvStyle2.BackColor = SystemColors.Window;
            dgvStyle2.Font = new Font("Segoe UI", 9F);
            dgvStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dgvStyle2.SelectionBackColor = Color.FromArgb(16, 185, 129);
            dgvStyle2.SelectionForeColor = Color.White;
            dgvStyle2.WrapMode = DataGridViewTriState.False;
            dgvTaxistas.DefaultCellStyle = dgvStyle2;
            dgvTaxistas.Dock = DockStyle.Fill;
            dgvTaxistas.EnableHeadersVisualStyles = false;
            dgvTaxistas.Location = new Point(15, 80);
            dgvTaxistas.MultiSelect = false;
            dgvTaxistas.Name = "dgvTaxistas";
            dgvTaxistas.ReadOnly = true;
            dgvTaxistas.RowHeadersVisible = false;
            dgvTaxistas.RowTemplate.Height = 30;
            dgvTaxistas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaxistas.Size = new Size(530, 545);
            dgvTaxistas.TabIndex = 2;
            dgvTaxistas.SelectionChanged += DgvTaxistas_SelectionChanged;
            dgvTaxistas.CellDoubleClick += DgvTaxistas_CellDoubleClick;
            //
            // ControlTaxistas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Name = "ControlTaxistas";
            Size = new Size(900, 640);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaxistas).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
