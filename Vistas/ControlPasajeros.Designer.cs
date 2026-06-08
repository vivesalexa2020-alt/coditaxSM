namespace TaxisSMG.Vistas
{
    partial class ControlPasajeros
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
            panelForm = new Panel();
            lblFormTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEdad = new Label();
            numEdad = new NumericUpDown();
            lblGenero = new Label();
            cmbGenero = new ComboBox();
            lblDestino = new Label();
            cmbDestino = new ComboBox();
            lblDirOrigen = new Label();
            cmbDireccionOrigen = new ComboBox();
            lblHora = new Label();
            dtpHoraSolicitud = new DateTimePicker();
            lblHoraLleg = new Label();
            dtpHoraLlegada = new DateTimePicker();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblPtoRecogida = new Label();
            cmbPuntoRecogida = new ComboBox();
            lblHoraRes = new Label();
            dtpHoraReservada = new DateTimePicker();
            lblLugares = new Label();
            numLugares = new NumericUpDown();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            panelListado = new Panel();
            panelAcciones = new Panel();
            lblListado = new Label();
            btnEliminar = new Button();
            dgvPasajeros = new DataGridView();
            panelFooter = new Panel();
            lblTotalPasajeros = new Label();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLugares).BeginInit();
            panelListado.SuspendLayout();
            panelAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPasajeros).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            //
            // panelForm
            //
            panelForm.AutoScroll = true;
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(lblNombre);
            panelForm.Controls.Add(txtNombre);
            panelForm.Controls.Add(lblApellidos);
            panelForm.Controls.Add(txtApellidos);
            panelForm.Controls.Add(lblTelefono);
            panelForm.Controls.Add(txtTelefono);
            panelForm.Controls.Add(lblEdad);
            panelForm.Controls.Add(numEdad);
            panelForm.Controls.Add(lblGenero);
            panelForm.Controls.Add(cmbGenero);
            panelForm.Controls.Add(lblTipo);
            panelForm.Controls.Add(cmbTipo);
            panelForm.Controls.Add(lblHora);
            panelForm.Controls.Add(dtpHoraSolicitud);
            panelForm.Controls.Add(lblPtoRecogida);
            panelForm.Controls.Add(cmbPuntoRecogida);
            panelForm.Controls.Add(lblHoraRes);
            panelForm.Controls.Add(dtpHoraReservada);
            panelForm.Controls.Add(lblLugares);
            panelForm.Controls.Add(numLugares);
            panelForm.Controls.Add(lblDestino);
            panelForm.Controls.Add(cmbDestino);
            panelForm.Controls.Add(lblDirOrigen);
            panelForm.Controls.Add(cmbDireccionOrigen);
            panelForm.Controls.Add(lblHoraLleg);
            panelForm.Controls.Add(dtpHoraLlegada);
            panelForm.Controls.Add(btnNuevo);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnCancelar);
            panelForm.Dock = DockStyle.Left;
            panelForm.Location = new Point(0, 0);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(20);
            panelForm.Size = new Size(330, 724);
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
            lblFormTitulo.Text = "REGISTRAR PASAJERO";
            //
            // lblNombre
            //
            lblNombre.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(71, 85, 105);
            lblNombre.Location = new Point(20, 65);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(290, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(20, 87);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(290, 30);
            txtNombre.TabIndex = 2;
            //
            // lblApellidos
            //
            lblApellidos.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblApellidos.ForeColor = Color.FromArgb(71, 85, 105);
            lblApellidos.Location = new Point(20, 122);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(290, 20);
            lblApellidos.TabIndex = 3;
            lblApellidos.Text = "Apellidos";
            //
            // txtApellidos
            //
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Font = new Font("Segoe UI", 10F);
            txtApellidos.Location = new Point(20, 144);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(290, 30);
            txtApellidos.TabIndex = 4;
            //
            // lblTelefono
            //
            lblTelefono.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(71, 85, 105);
            lblTelefono.Location = new Point(20, 179);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(290, 20);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Telefono";
            //
            // txtTelefono
            //
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(20, 201);
            txtTelefono.MaxLength = 10;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(290, 30);
            txtTelefono.TabIndex = 6;
            //
            // lblEdad
            //
            lblEdad.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblEdad.ForeColor = Color.FromArgb(71, 85, 105);
            lblEdad.Location = new Point(20, 236);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(290, 20);
            lblEdad.TabIndex = 7;
            lblEdad.Text = "Edad";
            //
            // numEdad
            //
            numEdad.Location = new Point(20, 258);
            numEdad.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numEdad.Name = "numEdad";
            numEdad.Size = new Size(290, 27);
            numEdad.TabIndex = 8;
            //
            // lblGenero
            //
            lblGenero.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblGenero.ForeColor = Color.FromArgb(71, 85, 105);
            lblGenero.Location = new Point(20, 290);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(290, 20);
            lblGenero.TabIndex = 9;
            lblGenero.Text = "Genero";
            //
            // cmbGenero
            //
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenero.Items.AddRange(new object[] { "Femenino", "Masculino", "Otro" });
            cmbGenero.Location = new Point(20, 312);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(290, 28);
            cmbGenero.TabIndex = 10;
            //
            // lblTipo
            //
            lblTipo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTipo.ForeColor = Color.FromArgb(71, 85, 105);
            lblTipo.Location = new Point(20, 355);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(290, 20);
            lblTipo.TabIndex = 11;
            lblTipo.Text = "Tipo de servicio";
            //
            // cmbTipo
            //
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.AddRange(new object[] { "Presencial", "Reservada" });
            cmbTipo.Location = new Point(20, 377);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(290, 28);
            cmbTipo.TabIndex = 12;
            //
            // lblHora
            //
            lblHora.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblHora.ForeColor = Color.FromArgb(71, 85, 105);
            lblHora.Location = new Point(20, 420);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(290, 20);
            lblHora.TabIndex = 13;
            lblHora.Text = "Hora de solicitud";
            //
            // dtpHoraSolicitud
            //
            dtpHoraSolicitud.Checked = false;
            dtpHoraSolicitud.CustomFormat = "HH:mm";
            dtpHoraSolicitud.Format = DateTimePickerFormat.Time;
            dtpHoraSolicitud.Location = new Point(20, 442);
            dtpHoraSolicitud.Name = "dtpHoraSolicitud";
            dtpHoraSolicitud.ShowCheckBox = true;
            dtpHoraSolicitud.Size = new Size(290, 27);
            dtpHoraSolicitud.TabIndex = 14;
            //
            // lblPtoRecogida
            //
            lblPtoRecogida.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPtoRecogida.ForeColor = Color.FromArgb(71, 85, 105);
            lblPtoRecogida.Location = new Point(20, 420);
            lblPtoRecogida.Name = "lblPtoRecogida";
            lblPtoRecogida.Size = new Size(290, 20);
            lblPtoRecogida.TabIndex = 15;
            lblPtoRecogida.Text = "Punto de recogida";
            //
            // cmbPuntoRecogida
            //
            cmbPuntoRecogida.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPuntoRecogida.Items.AddRange(new object[] { "Guadalupe Victoria", "Iturbide", "Oaxaca de Juárez", "Palo de Letra", "Paraje Ojo de Agua", "San Miguel el Grande", "Tlaxiaco" });
            cmbPuntoRecogida.Location = new Point(20, 442);
            cmbPuntoRecogida.Name = "cmbPuntoRecogida";
            cmbPuntoRecogida.Size = new Size(290, 28);
            cmbPuntoRecogida.TabIndex = 16;
            //
            // lblHoraRes
            //
            lblHoraRes.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblHoraRes.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraRes.Location = new Point(20, 480);
            lblHoraRes.Name = "lblHoraRes";
            lblHoraRes.Size = new Size(290, 20);
            lblHoraRes.TabIndex = 17;
            lblHoraRes.Text = "Hora reservada";
            //
            // dtpHoraReservada
            //
            dtpHoraReservada.Checked = false;
            dtpHoraReservada.CustomFormat = "HH:mm";
            dtpHoraReservada.Format = DateTimePickerFormat.Time;
            dtpHoraReservada.Location = new Point(20, 502);
            dtpHoraReservada.Name = "dtpHoraReservada";
            dtpHoraReservada.ShowCheckBox = true;
            dtpHoraReservada.Size = new Size(290, 27);
            dtpHoraReservada.TabIndex = 18;
            //
            // lblLugares
            //
            lblLugares.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblLugares.ForeColor = Color.FromArgb(71, 85, 105);
            lblLugares.Location = new Point(20, 540);
            lblLugares.Name = "lblLugares";
            lblLugares.Size = new Size(290, 20);
            lblLugares.TabIndex = 19;
            lblLugares.Text = "Lugares reservados";
            //
            // numLugares
            //
            numLugares.Location = new Point(20, 562);
            numLugares.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numLugares.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLugares.Name = "numLugares";
            numLugares.Size = new Size(290, 27);
            numLugares.TabIndex = 20;
            numLugares.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblDestino
            //
            lblDestino.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDestino.ForeColor = Color.FromArgb(71, 85, 105);
            lblDestino.Location = new Point(20, 610);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(290, 20);
            lblDestino.TabIndex = 21;
            lblDestino.Text = "Destino";
            //
            // cmbDestino
            //
            cmbDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestino.Items.AddRange(new object[] { "Guadalupe Victoria", "Iturbide", "Oaxaca de Juárez", "Palo de Letra", "Paraje Ojo de Agua", "San Miguel el Grande", "Tlaxiaco" });
            cmbDestino.Location = new Point(20, 632);
            cmbDestino.Name = "cmbDestino";
            cmbDestino.Size = new Size(290, 28);
            cmbDestino.TabIndex = 22;
            //
            // lblDirOrigen
            //
            lblDirOrigen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDirOrigen.ForeColor = Color.FromArgb(71, 85, 105);
            lblDirOrigen.Location = new Point(20, 670);
            lblDirOrigen.Name = "lblDirOrigen";
            lblDirOrigen.Size = new Size(290, 20);
            lblDirOrigen.TabIndex = 23;
            lblDirOrigen.Text = "Dirección de origen";
            //
            // cmbDireccionOrigen
            //
            cmbDireccionOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDireccionOrigen.Items.AddRange(new object[] { "Guadalupe Victoria", "Iturbide", "Oaxaca de Juárez", "Palo de Letra", "Paraje Ojo de Agua", "San Miguel el Grande", "Tlaxiaco" });
            cmbDireccionOrigen.Location = new Point(20, 692);
            cmbDireccionOrigen.Name = "cmbDireccionOrigen";
            cmbDireccionOrigen.Size = new Size(290, 28);
            cmbDireccionOrigen.TabIndex = 24;
            //
            // lblHoraLleg
            //
            lblHoraLleg.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblHoraLleg.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoraLleg.Location = new Point(20, 730);
            lblHoraLleg.Name = "lblHoraLleg";
            lblHoraLleg.Size = new Size(290, 20);
            lblHoraLleg.TabIndex = 25;
            lblHoraLleg.Text = "Hora de llegada";
            //
            // dtpHoraLlegada
            //
            dtpHoraLlegada.Checked = false;
            dtpHoraLlegada.CustomFormat = "HH:mm";
            dtpHoraLlegada.Format = DateTimePickerFormat.Time;
            dtpHoraLlegada.Location = new Point(20, 752);
            dtpHoraLlegada.Name = "dtpHoraLlegada";
            dtpHoraLlegada.ShowCheckBox = true;
            dtpHoraLlegada.Size = new Size(290, 27);
            dtpHoraLlegada.TabIndex = 26;
            //
            // btnNuevo
            //
            btnNuevo.BackColor = Color.FromArgb(59, 130, 246);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(20, 800);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(290, 38);
            btnNuevo.TabIndex = 27;
            btnNuevo.Text = "NUEVO";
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
            btnGuardar.Location = new Point(20, 848);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(290, 38);
            btnGuardar.TabIndex = 28;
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
            btnCancelar.Location = new Point(20, 896);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(290, 38);
            btnCancelar.TabIndex = 29;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            // 
            // panelListado
            // 
            panelListado.Controls.Add(panelAcciones);
            panelListado.Controls.Add(dgvPasajeros);
            panelListado.Controls.Add(panelFooter);
            panelListado.Dock = DockStyle.Fill;
            panelListado.Location = new Point(0, 0);
            panelListado.Name = "panelListado";
            panelListado.Padding = new Padding(20);
            panelListado.Size = new Size(1264, 724);
            panelListado.TabIndex = 1;
            // 
            // panelAcciones
            // 
            panelAcciones.BackColor = Color.FromArgb(248, 250, 252);
            panelAcciones.Controls.Add(lblListado);
            panelAcciones.Controls.Add(btnEliminar);
            panelAcciones.Dock = DockStyle.Top;
            panelAcciones.Location = new Point(20, 20);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Size = new Size(1224, 58);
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
            lblListado.Text = "Pasajeros Registrados";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(350, 8);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(105, 38);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvPasajeros
            // 
            dgvPasajeros.AllowUserToAddRows = false;
            dgvPasajeros.AllowUserToDeleteRows = false;
            dgvPasajeros.BackgroundColor = Color.White;
            dgvPasajeros.BorderStyle = BorderStyle.None;
            dgvPasajeros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPasajeros.ColumnHeadersHeight = 29;
            dgvPasajeros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPasajeros.Dock = DockStyle.Fill;
            dgvPasajeros.Location = new Point(20, 20);
            dgvPasajeros.MultiSelect = false;
            dgvPasajeros.Name = "dgvPasajeros";
            dgvPasajeros.ReadOnly = true;
            dgvPasajeros.RowHeadersVisible = false;
            dgvPasajeros.RowHeadersWidth = 51;
            dgvPasajeros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPasajeros.Size = new Size(1224, 644);
            dgvPasajeros.TabIndex = 1;
            dgvPasajeros.CellContentClick += dgvPasajeros_CellContentClick;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(241, 245, 249);
            panelFooter.Controls.Add(lblTotalPasajeros);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(20, 664);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(15, 8, 15, 8);
            panelFooter.Size = new Size(1224, 40);
            panelFooter.TabIndex = 2;
            // 
            // lblTotalPasajeros
            // 
            lblTotalPasajeros.Dock = DockStyle.Fill;
            lblTotalPasajeros.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalPasajeros.ForeColor = Color.FromArgb(30, 41, 59);
            lblTotalPasajeros.Location = new Point(15, 8);
            lblTotalPasajeros.Name = "lblTotalPasajeros";
            lblTotalPasajeros.Size = new Size(1194, 24);
            lblTotalPasajeros.TabIndex = 0;
            lblTotalPasajeros.Text = "Total pasajeros: 0";
            lblTotalPasajeros.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ControlPasajeros
            // 
            // NOTA: panelListado se agrega primero (índice 0) y panelForm segundo (índice 1).
            // En WinForms, el docking se procesa de mayor índice a menor índice.
            // Así panelForm (Left, índice 1) se procesa primero y reserva 330px,
            // luego panelListado (Fill, índice 0) ocupa el espacio restante sin solaparse.
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelListado);
            Controls.Add(panelForm);
            Name = "ControlPasajeros";
            Size = new Size(1264, 724);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLugares).EndInit();
            panelListado.ResumeLayout(false);
            panelAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPasajeros).EndInit();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelListado;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.ComboBox cmbDireccionOrigen;
        private System.Windows.Forms.DateTimePicker dtpHoraSolicitud;
        private System.Windows.Forms.DateTimePicker dtpHoraLlegada;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.NumericUpDown numEdad;
        private System.Windows.Forms.ComboBox cmbGenero;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.ComboBox cmbPuntoRecogida;
        private System.Windows.Forms.DateTimePicker dtpHoraReservada;
        private System.Windows.Forms.NumericUpDown numLugares;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.Label lblDirOrigen;
        private System.Windows.Forms.Label lblHoraLleg;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblPtoRecogida;
        private System.Windows.Forms.Label lblHoraRes;
        private System.Windows.Forms.Label lblLugares;
        private System.Windows.Forms.Label lblListado;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.DataGridView dgvPasajeros;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblTotalPasajeros;
    }
}
