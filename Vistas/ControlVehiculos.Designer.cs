namespace TaxisSMG.Vistas
{
    partial class ControlVehiculos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.Label lblNumeroEconomico;
        private System.Windows.Forms.TextBox txtNumeroEconomico;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.NumericUpDown numAnio;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label lblPropietario;
        private System.Windows.Forms.TextBox txtPropietario;
        private System.Windows.Forms.Label lblConductorAsignado;
        private System.Windows.Forms.ComboBox cmbConductorAsignado;
        private System.Windows.Forms.Label lblNumeroSerie;
        private System.Windows.Forms.TextBox txtNumeroSerie;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvVehiculos;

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
            btnGuardar = new Button();
            btnNuevo = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            txtColor = new TextBox();
            lblColor = new Label();
            txtPropietario = new TextBox();
            lblPropietario = new Label();
            cmbConductorAsignado = new ComboBox();
            lblConductorAsignado = new Label();
            txtNumeroSerie = new TextBox();
            lblNumeroSerie = new Label();
            numAnio = new NumericUpDown();
            lblAnio = new Label();
            txtModelo = new TextBox();
            lblModelo = new Label();
            txtMarca = new TextBox();
            lblMarca = new Label();
            txtPlaca = new TextBox();
            lblPlaca = new Label();
            txtNumeroEconomico = new TextBox();
            lblNumeroEconomico = new Label();
            lblFormTitulo = new Label();
            panelGrid = new Panel();
            dgvVehiculos = new DataGridView();
            txtBuscar = new TextBox();
            lblGridTitulo = new Label();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            //
            // panelForm
            //
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(btnCancelar);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnNuevo);
            panelForm.Controls.Add(cmbEstado);
            panelForm.Controls.Add(lblEstado);
            panelForm.Controls.Add(cmbConductorAsignado);
            panelForm.Controls.Add(lblConductorAsignado);
            panelForm.Controls.Add(txtPropietario);
            panelForm.Controls.Add(lblPropietario);
            panelForm.Controls.Add(txtColor);
            panelForm.Controls.Add(lblColor);
            panelForm.Controls.Add(txtNumeroSerie);
            panelForm.Controls.Add(lblNumeroSerie);
            panelForm.Controls.Add(numAnio);
            panelForm.Controls.Add(lblAnio);
            panelForm.Controls.Add(txtModelo);
            panelForm.Controls.Add(lblModelo);
            panelForm.Controls.Add(txtMarca);
            panelForm.Controls.Add(lblMarca);
            panelForm.Controls.Add(txtPlaca);
            panelForm.Controls.Add(lblPlaca);
            panelForm.Controls.Add(txtNumeroEconomico);
            panelForm.Controls.Add(lblNumeroEconomico);
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Dock = DockStyle.Left;
            panelForm.Location = new Point(0, 0);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(340, 620);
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
            lblFormTitulo.Text = "DATOS DE LA UNIDAD";
            //
            // lblNumeroEconomico
            //
            lblNumeroEconomico.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNumeroEconomico.ForeColor = Color.FromArgb(71, 85, 105);
            lblNumeroEconomico.Location = new Point(16, 52);
            lblNumeroEconomico.Name = "lblNumeroEconomico";
            lblNumeroEconomico.Size = new Size(308, 18);
            lblNumeroEconomico.TabIndex = 1;
            lblNumeroEconomico.Text = "Número Económico";
            //
            // txtNumeroEconomico
            //
            txtNumeroEconomico.BackColor = Color.FromArgb(248, 250, 252);
            txtNumeroEconomico.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroEconomico.Font = new Font("Segoe UI", 10F);
            txtNumeroEconomico.ForeColor = Color.FromArgb(15, 23, 42);
            txtNumeroEconomico.Location = new Point(16, 72);
            txtNumeroEconomico.Name = "txtNumeroEconomico";
            txtNumeroEconomico.Size = new Size(308, 25);
            txtNumeroEconomico.TabIndex = 2;
            //
            // lblPlaca
            //
            lblPlaca.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPlaca.ForeColor = Color.FromArgb(71, 85, 105);
            lblPlaca.Location = new Point(16, 108);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(308, 18);
            lblPlaca.TabIndex = 3;
            lblPlaca.Text = "Placas";
            //
            // txtPlaca
            //
            txtPlaca.BackColor = Color.FromArgb(248, 250, 252);
            txtPlaca.BorderStyle = BorderStyle.FixedSingle;
            txtPlaca.Font = new Font("Segoe UI", 10F);
            txtPlaca.ForeColor = Color.FromArgb(15, 23, 42);
            txtPlaca.Location = new Point(16, 128);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(308, 25);
            txtPlaca.TabIndex = 4;
            //
            // lblMarca
            //
            lblMarca.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(71, 85, 105);
            lblMarca.Location = new Point(16, 164);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(140, 18);
            lblMarca.TabIndex = 5;
            lblMarca.Text = "Marca";
            //
            // txtMarca
            //
            txtMarca.BackColor = Color.FromArgb(248, 250, 252);
            txtMarca.BorderStyle = BorderStyle.FixedSingle;
            txtMarca.Font = new Font("Segoe UI", 10F);
            txtMarca.ForeColor = Color.FromArgb(15, 23, 42);
            txtMarca.Location = new Point(16, 184);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(145, 25);
            txtMarca.TabIndex = 6;
            //
            // lblModelo
            //
            lblModelo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblModelo.ForeColor = Color.FromArgb(71, 85, 105);
            lblModelo.Location = new Point(175, 164);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(149, 18);
            lblModelo.TabIndex = 7;
            lblModelo.Text = "Modelo";
            //
            // txtModelo
            //
            txtModelo.BackColor = Color.FromArgb(248, 250, 252);
            txtModelo.BorderStyle = BorderStyle.FixedSingle;
            txtModelo.Font = new Font("Segoe UI", 10F);
            txtModelo.ForeColor = Color.FromArgb(15, 23, 42);
            txtModelo.Location = new Point(175, 184);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(149, 25);
            txtModelo.TabIndex = 8;
            //
            // lblAnio
            //
            lblAnio.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAnio.ForeColor = Color.FromArgb(71, 85, 105);
            lblAnio.Location = new Point(16, 220);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(140, 18);
            lblAnio.TabIndex = 9;
            lblAnio.Text = "Modelo / Año";
            //
            // numAnio
            //
            numAnio.BackColor = Color.FromArgb(248, 250, 252);
            numAnio.BorderStyle = BorderStyle.FixedSingle;
            numAnio.Font = new Font("Segoe UI", 10F);
            numAnio.ForeColor = Color.FromArgb(15, 23, 42);
            numAnio.Location = new Point(16, 240);
            numAnio.Maximum = 2035;
            numAnio.Minimum = 1990;
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(145, 25);
            numAnio.TabIndex = 10;
            //
            // lblColor
            //
            lblColor.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblColor.ForeColor = Color.FromArgb(71, 85, 105);
            lblColor.Location = new Point(16, 276);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(140, 18);
            lblColor.TabIndex = 11;
            lblColor.Text = "Color";
            //
            // txtColor
            //
            txtColor.BackColor = Color.FromArgb(248, 250, 252);
            txtColor.BorderStyle = BorderStyle.FixedSingle;
            txtColor.Font = new Font("Segoe UI", 10F);
            txtColor.ForeColor = Color.FromArgb(15, 23, 42);
            txtColor.Location = new Point(16, 296);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(145, 25);
            txtColor.TabIndex = 12;
            //
            // lblNumeroSerie
            //
            lblNumeroSerie.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNumeroSerie.ForeColor = Color.FromArgb(71, 85, 105);
            lblNumeroSerie.Location = new Point(175, 276);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(149, 18);
            lblNumeroSerie.TabIndex = 13;
            lblNumeroSerie.Text = "Número de Serie (VIN)";
            //
            // txtNumeroSerie
            //
            txtNumeroSerie.BackColor = Color.FromArgb(248, 250, 252);
            txtNumeroSerie.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroSerie.Font = new Font("Segoe UI", 10F);
            txtNumeroSerie.ForeColor = Color.FromArgb(15, 23, 42);
            txtNumeroSerie.Location = new Point(175, 296);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(149, 25);
            txtNumeroSerie.TabIndex = 14;
            //
            // lblPropietario
            //
            lblPropietario.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPropietario.ForeColor = Color.FromArgb(71, 85, 105);
            lblPropietario.Location = new Point(16, 332);
            lblPropietario.Name = "lblPropietario";
            lblPropietario.Size = new Size(140, 18);
            lblPropietario.TabIndex = 15;
            lblPropietario.Text = "Propietario";
            //
            // txtPropietario
            //
            txtPropietario.BackColor = Color.FromArgb(248, 250, 252);
            txtPropietario.BorderStyle = BorderStyle.FixedSingle;
            txtPropietario.Font = new Font("Segoe UI", 10F);
            txtPropietario.ForeColor = Color.FromArgb(15, 23, 42);
            txtPropietario.Location = new Point(16, 352);
            txtPropietario.Name = "txtPropietario";
            txtPropietario.Size = new Size(145, 25);
            txtPropietario.TabIndex = 16;
            //
            // lblConductorAsignado
            //
            lblConductorAsignado.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblConductorAsignado.ForeColor = Color.FromArgb(71, 85, 105);
            lblConductorAsignado.Location = new Point(175, 332);
            lblConductorAsignado.Name = "lblConductorAsignado";
            lblConductorAsignado.Size = new Size(149, 18);
            lblConductorAsignado.TabIndex = 17;
            lblConductorAsignado.Text = "Conductor Asignado";
            //
            // cmbConductorAsignado
            //
            cmbConductorAsignado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConductorAsignado.FlatStyle = FlatStyle.Flat;
            cmbConductorAsignado.Font = new Font("Segoe UI", 10F);
            cmbConductorAsignado.ForeColor = Color.FromArgb(15, 23, 42);
            cmbConductorAsignado.Location = new Point(175, 352);
            cmbConductorAsignado.Name = "cmbConductorAsignado";
            cmbConductorAsignado.Size = new Size(149, 25);
            cmbConductorAsignado.TabIndex = 18;
            //
            // lblEstado
            //
            lblEstado.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEstado.ForeColor = Color.FromArgb(71, 85, 105);
            lblEstado.Location = new Point(16, 396);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(308, 18);
            lblEstado.TabIndex = 19;
            lblEstado.Text = "Estado";
            //
            // cmbEstado
            //
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 10F);
            cmbEstado.Items.Add("Disponible");
            cmbEstado.Items.Add("En el taller");
            cmbEstado.Items.Add("Fuera de servicio");
            cmbEstado.Location = new Point(16, 416);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(308, 25);
            cmbEstado.TabIndex = 20;
            //
            // btnNuevo
            //
            btnNuevo.BackColor = Color.FromArgb(59, 130, 246);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(16, 456);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(145, 38);
            btnNuevo.TabIndex = 21;
            btnNuevo.Text = "NUEVA UNIDAD";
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
            btnGuardar.Location = new Point(175, 456);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(149, 38);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            //
            // btnCancelar
            //
            btnCancelar.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(16, 506);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(308, 38);
            btnCancelar.TabIndex = 23;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            //
            // panelGrid
            //
            panelGrid.Controls.Add(dgvVehiculos);
            panelGrid.Controls.Add(txtBuscar);
            panelGrid.Controls.Add(lblGridTitulo);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(340, 0);
            panelGrid.Name = "panelGrid";
            panelGrid.Padding = new Padding(15);
            panelGrid.Size = new Size(560, 620);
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
            lblGridTitulo.Text = "Lista de Unidades";
            //
            // txtBuscar
            //
            txtBuscar.BackColor = Color.FromArgb(241, 245, 249);
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.ForeColor = Color.FromArgb(100, 116, 139);
            txtBuscar.Location = new Point(15, 48);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(530, 25);
            txtBuscar.TabIndex = 1;
            txtBuscar.Text = "Buscar por número económico o placas...";
            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            //
            // dgvVehiculos
            //
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.BackgroundColor = Color.White;
            dgvVehiculos.BorderStyle = BorderStyle.None;
            dgvVehiculos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dgvStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dgvStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dgvStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvStyle1.SelectionForeColor = SystemColors.HighlightText;
            dgvStyle1.WrapMode = DataGridViewTriState.True;
            dgvVehiculos.ColumnHeadersDefaultCellStyle = dgvStyle1;
            dgvVehiculos.ColumnHeadersHeight = 35;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvStyle2.BackColor = SystemColors.Window;
            dgvStyle2.Font = new Font("Segoe UI", 9F);
            dgvStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dgvStyle2.SelectionBackColor = Color.FromArgb(16, 185, 129);
            dgvStyle2.SelectionForeColor = Color.White;
            dgvStyle2.WrapMode = DataGridViewTriState.False;
            dgvVehiculos.DefaultCellStyle = dgvStyle2;
            dgvVehiculos.Dock = DockStyle.Fill;
            dgvVehiculos.EnableHeadersVisualStyles = false;
            dgvVehiculos.Location = new Point(15, 80);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.RowTemplate.Height = 30;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(530, 525);
            dgvVehiculos.TabIndex = 2;
            dgvVehiculos.SelectionChanged += DgvVehiculos_SelectionChanged;
            dgvVehiculos.CellDoubleClick += DgvVehiculos_CellDoubleClick;
            //
            // ControlVehiculos
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Name = "ControlVehiculos";
            Size = new Size(900, 620);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
