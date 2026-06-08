namespace TaxisSMG.Vistas
{
    partial class ControlPaqueteria
    {
        private System.ComponentModel.IContainer components = null;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelForm = new Panel();
            lblFormTitulo = new Label();
            lblRemitente = new Label();
            txtRemitente = new TextBox();
            lblDestinatario = new Label();
            txtDestinatario = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDirOrigen = new Label();
            txtDireccionOrigen = new TextBox();
            lblDirDestino = new Label();
            txtDireccionDestino = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblPeso = new Label();
            numPeso = new NumericUpDown();
            lblPrecio = new Label();
            numPrecio = new NumericUpDown();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblEstadoPaquete = new Label();
            cmbEstado = new ComboBox();
            lblTaxista = new Label();
            cmbTaxista = new ComboBox();
            lblVehiculo = new Label();
            cmbVehiculo = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            panelListado = new Panel();
            panelAcciones = new Panel();
            lblListado = new Label();
            lblBuscarIcono = new Label();
            txtBuscar = new TextBox();
            btnEliminar = new Button();
            dgvPaquetes = new DataGridView();
            panelFooter = new Panel();
            lblTotal = new Label();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            panelListado.SuspendLayout();
            panelAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaquetes).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.AutoScroll = true;
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(lblRemitente);
            panelForm.Controls.Add(txtRemitente);
            panelForm.Controls.Add(lblDestinatario);
            panelForm.Controls.Add(txtDestinatario);
            panelForm.Controls.Add(lblTelefono);
            panelForm.Controls.Add(txtTelefono);
            panelForm.Controls.Add(lblDirOrigen);
            panelForm.Controls.Add(txtDireccionOrigen);
            panelForm.Controls.Add(lblDirDestino);
            panelForm.Controls.Add(txtDireccionDestino);
            panelForm.Controls.Add(lblDescripcion);
            panelForm.Controls.Add(txtDescripcion);
            panelForm.Controls.Add(lblPeso);
            panelForm.Controls.Add(numPeso);
            panelForm.Controls.Add(lblPrecio);
            panelForm.Controls.Add(numPrecio);
            panelForm.Controls.Add(lblFecha);
            panelForm.Controls.Add(dtpFecha);
            panelForm.Controls.Add(lblEstadoPaquete);
            panelForm.Controls.Add(cmbEstado);
            panelForm.Controls.Add(lblTaxista);
            panelForm.Controls.Add(cmbTaxista);
            panelForm.Controls.Add(lblVehiculo);
            panelForm.Controls.Add(cmbVehiculo);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnCancelar);
            panelForm.Dock = DockStyle.Left;
            panelForm.Location = new Point(0, 0);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(20);
            panelForm.Size = new Size(330, 730);
            panelForm.TabIndex = 0;
            // 
            // lblFormTitulo
            // 
            lblFormTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitulo.Location = new Point(20, 20);
            lblFormTitulo.Name = "lblFormTitulo";
            lblFormTitulo.Size = new Size(290, 30);
            lblFormTitulo.TabIndex = 0;
            lblFormTitulo.Text = "REGISTRAR PAQUETE";
            // 
            // lblRemitente
            // 
            lblRemitente.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRemitente.ForeColor = Color.FromArgb(71, 85, 105);
            lblRemitente.Location = new Point(20, 70);
            lblRemitente.Name = "lblRemitente";
            lblRemitente.Size = new Size(290, 20);
            lblRemitente.TabIndex = 1;
            lblRemitente.Text = "Remitente";
            // 
            // txtRemitente
            // 
            txtRemitente.BorderStyle = BorderStyle.FixedSingle;
            txtRemitente.Font = new Font("Segoe UI", 10F);
            txtRemitente.Location = new Point(20, 92);
            txtRemitente.Name = "txtRemitente";
            txtRemitente.Size = new Size(290, 30);
            txtRemitente.TabIndex = 2;
            // 
            // lblDestinatario
            // 
            lblDestinatario.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDestinatario.ForeColor = Color.FromArgb(71, 85, 105);
            lblDestinatario.Location = new Point(20, 132);
            lblDestinatario.Name = "lblDestinatario";
            lblDestinatario.Size = new Size(290, 20);
            lblDestinatario.TabIndex = 3;
            lblDestinatario.Text = "Destinatario";
            // 
            // txtDestinatario
            // 
            txtDestinatario.BorderStyle = BorderStyle.FixedSingle;
            txtDestinatario.Font = new Font("Segoe UI", 10F);
            txtDestinatario.Location = new Point(20, 154);
            txtDestinatario.Name = "txtDestinatario";
            txtDestinatario.Size = new Size(290, 30);
            txtDestinatario.TabIndex = 4;
            // 
            // lblTelefono
            // 
            lblTelefono.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(71, 85, 105);
            lblTelefono.Location = new Point(20, 194);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(290, 20);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono destinatario";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(20, 216);
            txtTelefono.MaxLength = 10;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(290, 30);
            txtTelefono.TabIndex = 6;
            // 
            // lblDirOrigen
            // 
            lblDirOrigen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDirOrigen.ForeColor = Color.FromArgb(71, 85, 105);
            lblDirOrigen.Location = new Point(20, 256);
            lblDirOrigen.Name = "lblDirOrigen";
            lblDirOrigen.Size = new Size(290, 20);
            lblDirOrigen.TabIndex = 7;
            lblDirOrigen.Text = "Dirección de origen";
            // 
            // txtDireccionOrigen
            // 
            txtDireccionOrigen.BorderStyle = BorderStyle.FixedSingle;
            txtDireccionOrigen.Font = new Font("Segoe UI", 10F);
            txtDireccionOrigen.Location = new Point(20, 278);
            txtDireccionOrigen.Name = "txtDireccionOrigen";
            txtDireccionOrigen.Size = new Size(290, 30);
            txtDireccionOrigen.TabIndex = 8;
            // 
            // lblDirDestino
            // 
            lblDirDestino.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDirDestino.ForeColor = Color.FromArgb(71, 85, 105);
            lblDirDestino.Location = new Point(20, 318);
            lblDirDestino.Name = "lblDirDestino";
            lblDirDestino.Size = new Size(290, 20);
            lblDirDestino.TabIndex = 9;
            lblDirDestino.Text = "Dirección de destino";
            // 
            // txtDireccionDestino
            // 
            txtDireccionDestino.BorderStyle = BorderStyle.FixedSingle;
            txtDireccionDestino.Font = new Font("Segoe UI", 10F);
            txtDireccionDestino.Location = new Point(20, 340);
            txtDireccionDestino.Name = "txtDireccionDestino";
            txtDireccionDestino.Size = new Size(290, 30);
            txtDireccionDestino.TabIndex = 10;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDescripcion.ForeColor = Color.FromArgb(71, 85, 105);
            lblDescripcion.Location = new Point(20, 380);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(290, 20);
            lblDescripcion.TabIndex = 11;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Location = new Point(20, 402);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(290, 30);
            txtDescripcion.TabIndex = 12;
            // 
            // lblPeso
            // 
            lblPeso.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPeso.ForeColor = Color.FromArgb(71, 85, 105);
            lblPeso.Location = new Point(20, 442);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(290, 20);
            lblPeso.TabIndex = 13;
            lblPeso.Text = "Peso (kg)";
            // 
            // numPeso
            // 
            numPeso.DecimalPlaces = 2;
            numPeso.Location = new Point(20, 464);
            numPeso.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(290, 27);
            numPeso.TabIndex = 14;
            // 
            // lblPrecio
            // 
            lblPrecio.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPrecio.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrecio.Location = new Point(20, 504);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(290, 20);
            lblPrecio.TabIndex = 15;
            lblPrecio.Text = "Precio ($)";
            // 
            // numPrecio
            // 
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(20, 526);
            numPrecio.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(290, 27);
            numPrecio.TabIndex = 16;
            // 
            // lblFecha
            // 
            lblFecha.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblFecha.ForeColor = Color.FromArgb(71, 85, 105);
            lblFecha.Location = new Point(20, 566);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(290, 20);
            lblFecha.TabIndex = 17;
            lblFecha.Text = "Fecha de envío";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(20, 588);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(290, 27);
            dtpFecha.TabIndex = 18;
            dtpFecha.Value = new DateTime(2026, 6, 6, 0, 0, 0, 0);
            // 
            // lblEstadoPaquete
            // 
            lblEstadoPaquete.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblEstadoPaquete.ForeColor = Color.FromArgb(71, 85, 105);
            lblEstadoPaquete.Location = new Point(20, 628);
            lblEstadoPaquete.Name = "lblEstadoPaquete";
            lblEstadoPaquete.Size = new Size(290, 20);
            lblEstadoPaquete.TabIndex = 19;
            lblEstadoPaquete.Text = "Estado";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "Pendiente", "En tránsito", "Entregado" });
            cmbEstado.Location = new Point(20, 650);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(290, 28);
            cmbEstado.TabIndex = 20;
            // 
            // lblTaxista
            // 
            lblTaxista.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTaxista.ForeColor = Color.FromArgb(71, 85, 105);
            lblTaxista.Location = new Point(20, 690);
            lblTaxista.Name = "lblTaxista";
            lblTaxista.Size = new Size(290, 20);
            lblTaxista.TabIndex = 21;
            lblTaxista.Text = "Chofer asignado";
            // 
            // cmbTaxista
            // 
            cmbTaxista.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaxista.Location = new Point(20, 712);
            cmbTaxista.Name = "cmbTaxista";
            cmbTaxista.Size = new Size(290, 28);
            cmbTaxista.TabIndex = 22;
            // 
            // lblVehiculo
            // 
            lblVehiculo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblVehiculo.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehiculo.Location = new Point(20, 752);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new Size(290, 20);
            lblVehiculo.TabIndex = 23;
            lblVehiculo.Text = "Unidad asignada";
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculo.Location = new Point(20, 774);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(290, 28);
            cmbVehiculo.TabIndex = 24;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(20, 824);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(290, 38);
            btnGuardar.TabIndex = 25;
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
            btnCancelar.Location = new Point(20, 872);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(290, 38);
            btnCancelar.TabIndex = 26;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            // 
            // panelListado
            // 
            panelListado.Controls.Add(panelAcciones);
            panelListado.Controls.Add(dgvPaquetes);
            panelListado.Controls.Add(panelFooter);
            panelListado.Dock = DockStyle.Fill;
            panelListado.Location = new Point(0, 0);
            panelListado.Name = "panelListado";
            panelListado.Padding = new Padding(20);
            panelListado.Size = new Size(857, 730);
            panelListado.TabIndex = 1;
            // 
            // panelAcciones
            // 
            panelAcciones.BackColor = Color.FromArgb(248, 250, 252);
            panelAcciones.Controls.Add(lblListado);
            panelAcciones.Controls.Add(lblBuscarIcono);
            panelAcciones.Controls.Add(txtBuscar);
            panelAcciones.Controls.Add(btnEliminar);
            panelAcciones.Dock = DockStyle.Top;
            panelAcciones.Location = new Point(20, 20);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Size = new Size(817, 58);
            panelAcciones.TabIndex = 0;
            // 
            // lblListado
            // 
            lblListado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListado.ForeColor = Color.FromArgb(15, 23, 42);
            lblListado.Location = new Point(0, 12);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(260, 30);
            lblListado.TabIndex = 0;
            lblListado.Text = "Paquetes Registrados";
            // 
            // lblBuscarIcono
            // 
            lblBuscarIcono.Font = new Font("Segoe UI", 11F);
            lblBuscarIcono.Location = new Point(250, 12);
            lblBuscarIcono.Name = "lblBuscarIcono";
            lblBuscarIcono.Size = new Size(25, 25);
            lblBuscarIcono.TabIndex = 1;
            lblBuscarIcono.Text = "🔍";
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(316, 12);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar...";
            txtBuscar.Size = new Size(310, 30);
            txtBuscar.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(649, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(105, 38);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvPaquetes
            // 
            dgvPaquetes.AllowUserToAddRows = false;
            dgvPaquetes.AllowUserToDeleteRows = false;
            dgvPaquetes.AutoGenerateColumns = true;
            dgvPaquetes.BackgroundColor = Color.White;
            dgvPaquetes.BorderStyle = BorderStyle.None;
            dgvPaquetes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dgvPaquetes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPaquetes.ColumnHeadersHeight = 30;
            dgvPaquetes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.75F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(59, 130, 246);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPaquetes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPaquetes.Dock = DockStyle.Fill;
            dgvPaquetes.EnableHeadersVisualStyles = false;
            dgvPaquetes.Location = new Point(20, 20);
            dgvPaquetes.MultiSelect = false;
            dgvPaquetes.Name = "dgvPaquetes";
            dgvPaquetes.ReadOnly = true;
            dgvPaquetes.RowHeadersVisible = false;
            dgvPaquetes.RowHeadersWidth = 51;
            dgvPaquetes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaquetes.Size = new Size(817, 650);
            dgvPaquetes.TabIndex = 1;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(241, 245, 249);
            panelFooter.Controls.Add(lblTotal);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(20, 670);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(15, 8, 15, 8);
            panelFooter.Size = new Size(817, 40);
            panelFooter.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(30, 41, 59);
            lblTotal.Location = new Point(0, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 23);
            lblTotal.TabIndex = 0;
            // 
            // ControlPaqueteria
            // 
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelForm);
            Controls.Add(panelListado);
            Name = "ControlPaqueteria";
            Size = new Size(857, 730);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            panelListado.ResumeLayout(false);
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaquetes).EndInit();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelListado;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.TextBox txtRemitente;
        private System.Windows.Forms.TextBox txtDestinatario;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtDireccionOrigen;
        private System.Windows.Forms.TextBox txtDireccionDestino;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.NumericUpDown numPeso;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.ComboBox cmbTaxista;
        private System.Windows.Forms.ComboBox cmbVehiculo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvPaquetes;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblRemitente;
        private System.Windows.Forms.Label lblDestinatario;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblDirOrigen;
        private System.Windows.Forms.Label lblDirDestino;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblEstadoPaquete;
        private System.Windows.Forms.Label lblTaxista;
        private System.Windows.Forms.Label lblVehiculo;
        private System.Windows.Forms.Label lblListado;
        private System.Windows.Forms.Label lblBuscarIcono;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Panel panelFooter;
    }
}
