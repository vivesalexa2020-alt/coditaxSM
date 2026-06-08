namespace TaxisSMG.Vistas
{
    partial class ControlUsuarios
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Label lblFormTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.TextBox txtNombreCompleto;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.TableLayoutPanel layoutTopGrid;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvUsuarios;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            panelForm = new System.Windows.Forms.Panel();
            lblFormTitulo = new System.Windows.Forms.Label();
            lblUsuario = new System.Windows.Forms.Label();
            txtUsuario = new System.Windows.Forms.TextBox();
            lblContrasena = new System.Windows.Forms.Label();
            txtContrasena = new System.Windows.Forms.TextBox();
            lblNombreCompleto = new System.Windows.Forms.Label();
            txtNombreCompleto = new System.Windows.Forms.TextBox();
            lblRol = new System.Windows.Forms.Label();
            cmbRol = new System.Windows.Forms.ComboBox();
            lblEstado = new System.Windows.Forms.Label();
            cmbEstado = new System.Windows.Forms.ComboBox();
            btnGuardar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            panelGrid = new System.Windows.Forms.Panel();
            layoutTopGrid = new System.Windows.Forms.TableLayoutPanel();
            lblGridTitulo = new System.Windows.Forms.Label();
            btnNuevo = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            txtBuscar = new System.Windows.Forms.TextBox();
            dgvUsuarios = new System.Windows.Forms.DataGridView();
            panelForm.SuspendLayout();
            panelGrid.SuspendLayout();
            layoutTopGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();

            // panelForm
            panelForm.BackColor = System.Drawing.Color.White;
            panelForm.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(lblUsuario);
            panelForm.Controls.Add(txtUsuario);
            panelForm.Controls.Add(lblContrasena);
            panelForm.Controls.Add(txtContrasena);
            panelForm.Controls.Add(lblNombreCompleto);
            panelForm.Controls.Add(txtNombreCompleto);
            panelForm.Controls.Add(lblRol);
            panelForm.Controls.Add(cmbRol);
            panelForm.Controls.Add(lblEstado);
            panelForm.Controls.Add(cmbEstado);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnCancelar);
            panelForm.Dock = System.Windows.Forms.DockStyle.Left;
            panelForm.Location = new System.Drawing.Point(0, 0);
            panelForm.Name = "panelForm";
            panelForm.Size = new System.Drawing.Size(320, 600);
            panelForm.TabIndex = 0;

            // lblFormTitulo
            lblFormTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblFormTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblFormTitulo.Location = new System.Drawing.Point(20, 20);
            lblFormTitulo.Name = "lblFormTitulo";
            lblFormTitulo.Size = new System.Drawing.Size(280, 30);
            lblFormTitulo.TabIndex = 0;
            lblFormTitulo.Text = "NUEVO USUARIO";
            lblFormTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblUsuario
            lblUsuario.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblUsuario.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblUsuario.Location = new System.Drawing.Point(20, 70);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new System.Drawing.Size(280, 18);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Nombre de Usuario";

            // txtUsuario
            txtUsuario.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtUsuario.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtUsuario.Location = new System.Drawing.Point(20, 90);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new System.Drawing.Size(280, 25);
            txtUsuario.TabIndex = 2;

            // lblContrasena
            lblContrasena.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblContrasena.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblContrasena.Location = new System.Drawing.Point(20, 128);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new System.Drawing.Size(280, 18);
            lblContrasena.TabIndex = 3;
            lblContrasena.Text = "Contraseña";

            // txtContrasena
            txtContrasena.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtContrasena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtContrasena.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtContrasena.Location = new System.Drawing.Point(20, 148);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new System.Drawing.Size(280, 25);
            txtContrasena.TabIndex = 4;
            txtContrasena.UseSystemPasswordChar = true;

            // lblNombreCompleto
            lblNombreCompleto.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblNombreCompleto.Location = new System.Drawing.Point(20, 186);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new System.Drawing.Size(280, 18);
            lblNombreCompleto.TabIndex = 5;
            lblNombreCompleto.Text = "Nombre Completo";

            // txtNombreCompleto
            txtNombreCompleto.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtNombreCompleto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNombreCompleto.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtNombreCompleto.Location = new System.Drawing.Point(20, 206);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new System.Drawing.Size(280, 25);
            txtNombreCompleto.TabIndex = 6;

            // lblRol
            lblRol.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblRol.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblRol.Location = new System.Drawing.Point(20, 244);
            lblRol.Name = "lblRol";
            lblRol.Size = new System.Drawing.Size(280, 18);
            lblRol.TabIndex = 7;
            lblRol.Text = "Rol del Sistema";

            // cmbRol
            cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbRol.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Operador");
            cmbRol.Location = new System.Drawing.Point(20, 264);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new System.Drawing.Size(280, 25);
            cmbRol.TabIndex = 8;

            // lblEstado
            lblEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblEstado.Location = new System.Drawing.Point(20, 302);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new System.Drawing.Size(280, 18);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado";

            // cmbEstado
            cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Bloqueado");
            cmbEstado.Location = new System.Drawing.Point(20, 322);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new System.Drawing.Size(280, 25);
            cmbEstado.TabIndex = 10;

            // btnGuardar
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(20, 380);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(280, 40);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;

            // btnCancelar
            btnCancelar.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnCancelar.ForeColor = System.Drawing.Color.White;
            btnCancelar.Location = new System.Drawing.Point(20, 430);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new System.Drawing.Size(280, 35);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;

            // panelGrid
            panelGrid.Controls.Add(dgvUsuarios);
            panelGrid.Controls.Add(txtBuscar);
            panelGrid.Controls.Add(layoutTopGrid);
            panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            panelGrid.Location = new System.Drawing.Point(320, 0);
            panelGrid.Name = "panelGrid";
            panelGrid.Padding = new System.Windows.Forms.Padding(15);
            panelGrid.Size = new System.Drawing.Size(580, 600);
            panelGrid.TabIndex = 1;

            // layoutTopGrid
            layoutTopGrid.ColumnCount = 3;
            layoutTopGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layoutTopGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            layoutTopGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            layoutTopGrid.Controls.Add(lblGridTitulo, 0, 0);
            layoutTopGrid.Controls.Add(btnNuevo, 2, 0);
            layoutTopGrid.Controls.Add(btnEliminar, 1, 0);
            layoutTopGrid.Dock = System.Windows.Forms.DockStyle.Top;
            layoutTopGrid.Location = new System.Drawing.Point(15, 15);
            layoutTopGrid.Name = "layoutTopGrid";
            layoutTopGrid.RowCount = 1;
            layoutTopGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layoutTopGrid.Size = new System.Drawing.Size(550, 50);
            layoutTopGrid.TabIndex = 0;

            // lblGridTitulo
            lblGridTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblGridTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblGridTitulo.Location = new System.Drawing.Point(3, 0);
            lblGridTitulo.Name = "lblGridTitulo";
            lblGridTitulo.Size = new System.Drawing.Size(324, 50);
            lblGridTitulo.TabIndex = 0;
            lblGridTitulo.Text = "Usuarios del Sistema";
            lblGridTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnNuevo
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.Dock = System.Windows.Forms.DockStyle.Fill;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.Location = new System.Drawing.Point(443, 5);
            btnNuevo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(104, 40);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = false;

            // btnEliminar
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.Dock = System.Windows.Forms.DockStyle.Fill;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.Location = new System.Drawing.Point(333, 5);
            btnEliminar.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(104, 40);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;

            // txtBuscar
            txtBuscar.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtBuscar.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            txtBuscar.Location = new System.Drawing.Point(15, 72);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new System.Drawing.Size(544, 25);
            txtBuscar.TabIndex = 3;
            txtBuscar.Text = "Buscar por nombre de usuario...";

            // dgvUsuarios
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            dgvUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvUsuarios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvStyle1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dgvStyle1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dgvStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvUsuarios.ColumnHeadersDefaultCellStyle = dgvStyle1;
            dgvUsuarios.ColumnHeadersHeight = 35;
            dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvStyle2.BackColor = System.Drawing.SystemColors.Window;
            dgvStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            dgvStyle2.SelectionForeColor = System.Drawing.Color.White;
            dgvStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvUsuarios.DefaultCellStyle = dgvStyle2;
            dgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.Location = new System.Drawing.Point(15, 65);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.RowTemplate.Height = 32;
            dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new System.Drawing.Size(550, 520);
            dgvUsuarios.TabIndex = 1;

            // ControlUsuarios
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Name = "ControlUsuarios";
            Size = new System.Drawing.Size(900, 600);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            layoutTopGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
