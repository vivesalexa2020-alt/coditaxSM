namespace TaxisSMG.Vistas
{
    partial class ControlConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.TextBox txtOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.TextBox txtDestino;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        private System.Windows.Forms.TableLayoutPanel layoutAccionesGrid;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Panel panelBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvRutas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelForm = new Panel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            numPrecio = new NumericUpDown();
            lblPrecio = new Label();
            txtDestino = new TextBox();
            lblDestino = new Label();
            txtOrigen = new TextBox();
            lblOrigen = new Label();
            lblFormTitulo = new Label();
            panelGrid = new Panel();
            dgvRutas = new DataGridView();
            panelBuscar = new Panel();
            txtBuscar = new TextBox();
            layoutAccionesGrid = new TableLayoutPanel();
            lblGridTitulo = new Label();
            btnNuevo = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRutas).BeginInit();
            panelBuscar.SuspendLayout();
            layoutAccionesGrid.SuspendLayout();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(btnCancelar);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(cmbEstado);
            panelForm.Controls.Add(lblEstado);
            panelForm.Controls.Add(numPrecio);
            panelForm.Controls.Add(lblPrecio);
            panelForm.Controls.Add(txtDestino);
            panelForm.Controls.Add(lblDestino);
            panelForm.Controls.Add(txtOrigen);
            panelForm.Controls.Add(lblOrigen);
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Dock = DockStyle.Left;
            panelForm.Location = new Point(0, 0);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(377, 800);
            panelForm.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(29, 504);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(320, 47);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(29, 437);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(320, 53);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.FromArgb(248, 250, 252);
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 11F);
            cmbEstado.ForeColor = Color.FromArgb(15, 23, 42);
            cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cmbEstado.Location = new Point(29, 379);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(319, 33);
            cmbEstado.TabIndex = 7;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstado.ForeColor = Color.FromArgb(71, 85, 105);
            lblEstado.Location = new Point(29, 349);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(320, 27);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Estado";
            // 
            // numPrecio
            // 
            numPrecio.BackColor = Color.FromArgb(248, 250, 252);
            numPrecio.BorderStyle = BorderStyle.FixedSingle;
            numPrecio.DecimalPlaces = 2;
            numPrecio.Font = new Font("Segoe UI", 11F);
            numPrecio.ForeColor = Color.FromArgb(15, 23, 42);
            numPrecio.Location = new Point(29, 296);
            numPrecio.Margin = new Padding(3, 4, 3, 4);
            numPrecio.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(320, 32);
            numPrecio.TabIndex = 5;
            // 
            // lblPrecio
            // 
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrecio.Location = new Point(29, 267);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(320, 27);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio ($)";
            // 
            // txtDestino
            // 
            txtDestino.BackColor = Color.FromArgb(248, 250, 252);
            txtDestino.BorderStyle = BorderStyle.FixedSingle;
            txtDestino.Font = new Font("Segoe UI", 11F);
            txtDestino.ForeColor = Color.FromArgb(15, 23, 42);
            txtDestino.Location = new Point(29, 213);
            txtDestino.Margin = new Padding(3, 4, 3, 4);
            txtDestino.Name = "txtDestino";
            txtDestino.Size = new Size(320, 32);
            txtDestino.TabIndex = 3;
            // 
            // lblDestino
            // 
            lblDestino.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDestino.ForeColor = Color.FromArgb(71, 85, 105);
            lblDestino.Location = new Point(29, 184);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(320, 27);
            lblDestino.TabIndex = 2;
            lblDestino.Text = "Destino";
            // 
            // txtOrigen
            // 
            txtOrigen.BackColor = Color.FromArgb(248, 250, 252);
            txtOrigen.BorderStyle = BorderStyle.FixedSingle;
            txtOrigen.Font = new Font("Segoe UI", 11F);
            txtOrigen.ForeColor = Color.FromArgb(15, 23, 42);
            txtOrigen.Location = new Point(29, 131);
            txtOrigen.Margin = new Padding(3, 4, 3, 4);
            txtOrigen.Name = "txtOrigen";
            txtOrigen.Size = new Size(320, 32);
            txtOrigen.TabIndex = 1;
            // 
            // lblOrigen
            // 
            lblOrigen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrigen.ForeColor = Color.FromArgb(71, 85, 105);
            lblOrigen.Location = new Point(29, 101);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(320, 27);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen";
            // 
            // lblFormTitulo
            // 
            lblFormTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitulo.Location = new Point(29, 27);
            lblFormTitulo.Name = "lblFormTitulo";
            lblFormTitulo.Size = new Size(320, 40);
            lblFormTitulo.TabIndex = 0;
            lblFormTitulo.Text = "REGISTRAR TARIFA";
            lblFormTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelGrid
            // 
            panelGrid.Controls.Add(dgvRutas);
            panelGrid.Controls.Add(panelBuscar);
            panelGrid.Controls.Add(layoutAccionesGrid);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(377, 0);
            panelGrid.Margin = new Padding(3, 4, 3, 4);
            panelGrid.Name = "panelGrid";
            panelGrid.Padding = new Padding(17, 20, 17, 20);
            panelGrid.Size = new Size(709, 800);
            panelGrid.TabIndex = 1;
            // 
            // dgvRutas
            // 
            dgvRutas.AllowUserToAddRows = false;
            dgvRutas.AllowUserToDeleteRows = false;
            dgvRutas.BackgroundColor = Color.White;
            dgvRutas.BorderStyle = BorderStyle.None;
            dgvRutas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRutas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRutas.ColumnHeadersHeight = 35;
            dgvRutas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(16, 185, 129);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRutas.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRutas.Dock = DockStyle.Fill;
            dgvRutas.EnableHeadersVisualStyles = false;
            dgvRutas.Location = new Point(17, 154);
            dgvRutas.Margin = new Padding(3, 4, 3, 4);
            dgvRutas.MultiSelect = false;
            dgvRutas.Name = "dgvRutas";
            dgvRutas.ReadOnly = true;
            dgvRutas.RowHeadersVisible = false;
            dgvRutas.RowHeadersWidth = 51;
            dgvRutas.RowTemplate.Height = 32;
            dgvRutas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRutas.Size = new Size(675, 626);
            dgvRutas.TabIndex = 2;
            // 
            // panelBuscar
            // 
            panelBuscar.BackColor = Color.FromArgb(248, 250, 252);
            panelBuscar.Controls.Add(txtBuscar);
            panelBuscar.Dock = DockStyle.Top;
            panelBuscar.Location = new Point(17, 87);
            panelBuscar.Margin = new Padding(3, 4, 3, 4);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Padding = new Padding(0, 8, 0, 8);
            panelBuscar.Size = new Size(675, 67);
            panelBuscar.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.ForeColor = Color.FromArgb(15, 23, 42);
            txtBuscar.Location = new Point(0, 8);
            txtBuscar.Margin = new Padding(3, 4, 3, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por origen, destino o ruta...";
            txtBuscar.Size = new Size(675, 30);
            txtBuscar.TabIndex = 0;
            // 
            // layoutAccionesGrid
            // 
            layoutAccionesGrid.ColumnCount = 4;
            layoutAccionesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutAccionesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            layoutAccionesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            layoutAccionesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            layoutAccionesGrid.Controls.Add(lblGridTitulo, 0, 0);
            layoutAccionesGrid.Controls.Add(btnNuevo, 1, 0);
            layoutAccionesGrid.Controls.Add(btnModificar, 2, 0);
            layoutAccionesGrid.Controls.Add(btnEliminar, 3, 0);
            layoutAccionesGrid.Dock = DockStyle.Top;
            layoutAccionesGrid.Location = new Point(17, 20);
            layoutAccionesGrid.Margin = new Padding(3, 4, 3, 4);
            layoutAccionesGrid.Name = "layoutAccionesGrid";
            layoutAccionesGrid.RowCount = 1;
            layoutAccionesGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutAccionesGrid.Size = new Size(675, 67);
            layoutAccionesGrid.TabIndex = 0;
            // 
            // lblGridTitulo
            // 
            lblGridTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGridTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblGridTitulo.Location = new Point(3, 0);
            lblGridTitulo.Name = "lblGridTitulo";
            lblGridTitulo.Size = new Size(290, 67);
            lblGridTitulo.TabIndex = 0;
            lblGridTitulo.Text = "Tarifas";
            lblGridTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(16, 185, 129);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.Dock = DockStyle.Fill;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(300, 7);
            btnNuevo.Margin = new Padding(3, 7, 3, 7);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(120, 53);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "NUEVA TARIFA";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(59, 130, 246);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.Dock = DockStyle.Fill;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(426, 7);
            btnModificar.Margin = new Padding(3, 7, 3, 7);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 53);
            btnModificar.TabIndex = 2;
            btnModificar.Text = "EDITAR";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Dock = DockStyle.Fill;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(552, 7);
            btnEliminar.Margin = new Padding(3, 7, 3, 7);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 53);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // ControlConfiguracion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ControlConfiguracion";
            Size = new Size(1086, 800);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRutas).EndInit();
            panelBuscar.ResumeLayout(false);
            panelBuscar.PerformLayout();
            layoutAccionesGrid.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
