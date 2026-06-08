namespace TaxisSMG.Vistas
{
    partial class ControlLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPrincipal;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private FontAwesome.Sharp.IconButton iconoUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private FontAwesome.Sharp.IconButton iconoContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.LinkLabel lnkRecuperarContrasena;
        private System.Windows.Forms.Label lblCoditax;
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
            layoutPrincipal = new TableLayoutPanel();
            panelCard = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            iconoUsuario = new FontAwesome.Sharp.IconButton();
            txtUsuario = new TextBox();
            iconoContrasena = new FontAwesome.Sharp.IconButton();
            txtContrasena = new TextBox();
            lblError = new Label();
            btnIngresar = new Button();
            lblCoditax = new Label();
            lnkRecuperarContrasena = new LinkLabel();
            layoutPrincipal.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.BackColor = Color.FromArgb(15, 23, 42);
            layoutPrincipal.ColumnCount = 3;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 457F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutPrincipal.Controls.Add(panelCard, 1, 1);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Margin = new Padding(3, 4, 3, 4);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 693F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutPrincipal.Size = new Size(1029, 800);
            layoutPrincipal.TabIndex = 0;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(lblTitulo);
            panelCard.Controls.Add(lblSubtitulo);
            panelCard.Controls.Add(iconoUsuario);
            panelCard.Controls.Add(txtUsuario);
            panelCard.Controls.Add(iconoContrasena);
            panelCard.Controls.Add(txtContrasena);
            panelCard.Controls.Add(lblError);
            panelCard.Controls.Add(btnIngresar);
            panelCard.Controls.Add(lblCoditax);
            panelCard.Controls.Add(lnkRecuperarContrasena);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(289, 57);
            panelCard.Margin = new Padding(3, 4, 3, 4);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(451, 685);
            panelCard.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitulo.Location = new Point(23, 47);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(405, 47);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "BIENVENIDO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitulo.Location = new Point(23, 96);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(405, 29);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Ingresa tus credenciales para acceder";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // iconoUsuario
            // 
            iconoUsuario.BackColor = Color.Transparent;
            iconoUsuario.Enabled = false;
            iconoUsuario.FlatAppearance.BorderSize = 0;
            iconoUsuario.FlatStyle = FlatStyle.Flat;
            iconoUsuario.Font = new Font("Segoe UI", 9F);
            iconoUsuario.ForeColor = Color.FromArgb(71, 85, 105);
            iconoUsuario.IconChar = FontAwesome.Sharp.IconChar.User;
            iconoUsuario.IconColor = Color.FromArgb(71, 85, 105);
            iconoUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconoUsuario.IconSize = 18;
            iconoUsuario.Location = new Point(46, 276);
            iconoUsuario.Margin = new Padding(3, 4, 3, 4);
            iconoUsuario.Name = "iconoUsuario";
            iconoUsuario.Size = new Size(30, 33);
            iconoUsuario.TabIndex = 10;
            iconoUsuario.TabStop = false;
            iconoUsuario.UseVisualStyleBackColor = false;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(241, 245, 249);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            txtUsuario.Location = new Point(42, 273);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(365, 34);
            txtUsuario.TabIndex = 3;
            // 
            // iconoContrasena
            // 
            iconoContrasena.BackColor = Color.Transparent;
            iconoContrasena.Enabled = false;
            iconoContrasena.FlatAppearance.BorderSize = 0;
            iconoContrasena.FlatStyle = FlatStyle.Flat;
            iconoContrasena.Font = new Font("Segoe UI", 9F);
            iconoContrasena.ForeColor = Color.FromArgb(71, 85, 105);
            iconoContrasena.IconChar = FontAwesome.Sharp.IconChar.Lock;
            iconoContrasena.IconColor = Color.FromArgb(71, 85, 105);
            iconoContrasena.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconoContrasena.IconSize = 18;
            iconoContrasena.Location = new Point(46, 376);
            iconoContrasena.Margin = new Padding(3, 4, 3, 4);
            iconoContrasena.Name = "iconoContrasena";
            iconoContrasena.Size = new Size(30, 33);
            iconoContrasena.TabIndex = 11;
            iconoContrasena.TabStop = false;
            iconoContrasena.UseVisualStyleBackColor = false;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.FromArgb(241, 245, 249);
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.Font = new Font("Segoe UI", 12F);
            txtContrasena.ForeColor = Color.FromArgb(15, 23, 42);
            txtContrasena.Location = new Point(42, 373);
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.Size = new Size(365, 34);
            txtContrasena.TabIndex = 5;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Italic);
            lblError.ForeColor = Color.FromArgb(239, 68, 68);
            lblError.Location = new Point(42, 420);
            lblError.Name = "lblError";
            lblError.Size = new Size(366, 60);
            lblError.TabIndex = 6;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(37, 99, 235);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(42, 500);
            btnIngresar.Margin = new Padding(3, 4, 3, 4);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(366, 60);
            btnIngresar.TabIndex = 7;
            btnIngresar.Text = "ENTRAR";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lblCoditax
            // 
            lblCoditax.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCoditax.ForeColor = Color.Black;
            lblCoditax.Location = new Point(23, 150);
            lblCoditax.Name = "lblCoditax";
            lblCoditax.Size = new Size(405, 65);
            lblCoditax.TabIndex = 9;
            lblCoditax.Text = "CODITAX";
            lblCoditax.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lnkRecuperarContrasena
            // 
            lnkRecuperarContrasena.Font = new Font("Segoe UI", 9F);
            lnkRecuperarContrasena.LinkColor = Color.FromArgb(100, 116, 139);
            lnkRecuperarContrasena.Location = new Point(42, 576);
            lnkRecuperarContrasena.Name = "lnkRecuperarContrasena";
            lnkRecuperarContrasena.Size = new Size(366, 27);
            lnkRecuperarContrasena.TabIndex = 8;
            lnkRecuperarContrasena.TabStop = true;
            lnkRecuperarContrasena.Text = "¿Olvidaste tu contraseña? Recuperar acceso";
            lnkRecuperarContrasena.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ControlLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutPrincipal);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ControlLogin";
            Size = new Size(1029, 800);
            layoutPrincipal.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
