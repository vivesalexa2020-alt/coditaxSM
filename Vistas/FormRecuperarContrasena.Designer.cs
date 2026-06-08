namespace TaxisSMG.Vistas
{
    partial class FormRecuperarContrasena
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblInstruccion = new System.Windows.Forms.Label();
            this.lblUsuarioObjetivo = new System.Windows.Forms.Label();
            this.txtUsuarioObjetivo = new System.Windows.Forms.TextBox();
            this.lblNuevaContrasena = new System.Windows.Forms.Label();
            this.txtNuevaContrasena = new System.Windows.Forms.TextBox();
            this.lblConfirmarContrasena = new System.Windows.Forms.Label();
            this.txtConfirmarContrasena = new System.Windows.Forms.TextBox();
            this.lblContrasenaAdmin = new System.Windows.Forms.Label();
            this.txtContrasenaAdmin = new System.Windows.Forms.TextBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.btnRecuperar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblTitulo.Size = new System.Drawing.Size(365, 28);
            this.lblTitulo.Text = "Recuperar Contraseña";
            //
            // lblInstruccion
            //
            this.lblInstruccion.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular);
            this.lblInstruccion.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblInstruccion.Location = new System.Drawing.Point(25, 52);
            this.lblInstruccion.Size = new System.Drawing.Size(365, 30);
            this.lblInstruccion.Text = "Un administrador debe autorizar el restablecimiento con su contraseña.";
            //
            // lblUsuarioObjetivo
            //
            this.lblUsuarioObjetivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblUsuarioObjetivo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUsuarioObjetivo.Location = new System.Drawing.Point(25, 88);
            this.lblUsuarioObjetivo.Size = new System.Drawing.Size(365, 18);
            this.lblUsuarioObjetivo.Text = "Usuario a restablecer:";
            //
            // txtUsuarioObjetivo
            //
            this.txtUsuarioObjetivo.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtUsuarioObjetivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuarioObjetivo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsuarioObjetivo.Location = new System.Drawing.Point(25, 108);
            this.txtUsuarioObjetivo.Size = new System.Drawing.Size(365, 27);
            //
            // lblNuevaContrasena
            //
            this.lblNuevaContrasena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblNuevaContrasena.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblNuevaContrasena.Location = new System.Drawing.Point(25, 150);
            this.lblNuevaContrasena.Size = new System.Drawing.Size(365, 18);
            this.lblNuevaContrasena.Text = "Nueva contraseña:";
            //
            // txtNuevaContrasena
            //
            this.txtNuevaContrasena.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtNuevaContrasena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNuevaContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNuevaContrasena.Location = new System.Drawing.Point(25, 170);
            this.txtNuevaContrasena.PasswordChar = '*';
            this.txtNuevaContrasena.Size = new System.Drawing.Size(365, 27);
            this.txtNuevaContrasena.UseSystemPasswordChar = true;
            //
            // lblConfirmarContrasena
            //
            this.lblConfirmarContrasena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblConfirmarContrasena.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblConfirmarContrasena.Location = new System.Drawing.Point(25, 212);
            this.lblConfirmarContrasena.Size = new System.Drawing.Size(365, 18);
            this.lblConfirmarContrasena.Text = "Confirmar nueva contraseña:";
            //
            // txtConfirmarContrasena
            //
            this.txtConfirmarContrasena.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtConfirmarContrasena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmarContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmarContrasena.Location = new System.Drawing.Point(25, 232);
            this.txtConfirmarContrasena.PasswordChar = '*';
            this.txtConfirmarContrasena.Size = new System.Drawing.Size(365, 27);
            this.txtConfirmarContrasena.UseSystemPasswordChar = true;
            //
            // lblContrasenaAdmin
            //
            this.lblContrasenaAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblContrasenaAdmin.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblContrasenaAdmin.Location = new System.Drawing.Point(25, 274);
            this.lblContrasenaAdmin.Size = new System.Drawing.Size(365, 18);
            this.lblContrasenaAdmin.Text = "Contraseña del administrador (autorización):";
            //
            // txtContrasenaAdmin
            //
            this.txtContrasenaAdmin.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtContrasenaAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContrasenaAdmin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContrasenaAdmin.Location = new System.Drawing.Point(25, 294);
            this.txtContrasenaAdmin.PasswordChar = '*';
            this.txtContrasenaAdmin.Size = new System.Drawing.Size(365, 27);
            this.txtContrasenaAdmin.UseSystemPasswordChar = true;
            //
            // lblMensaje
            //
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblMensaje.Location = new System.Drawing.Point(25, 331);
            this.lblMensaje.Size = new System.Drawing.Size(365, 20);
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMensaje.Visible = false;
            //
            // btnRecuperar
            //
            this.btnRecuperar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnRecuperar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecuperar.FlatAppearance.BorderSize = 0;
            this.btnRecuperar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecuperar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRecuperar.ForeColor = System.Drawing.Color.White;
            this.btnRecuperar.Location = new System.Drawing.Point(25, 356);
            this.btnRecuperar.Size = new System.Drawing.Size(365, 36);
            this.btnRecuperar.Text = "RESTABLECER CONTRASEÑA";
            this.btnRecuperar.UseVisualStyleBackColor = false;
            //
            // btnCancelar
            //
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCancelar.Location = new System.Drawing.Point(212, 396);
            this.btnCancelar.Size = new System.Drawing.Size(177, 28);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo,
                this.lblInstruccion,
                this.lblUsuarioObjetivo,
                this.txtUsuarioObjetivo,
                this.lblNuevaContrasena,
                this.txtNuevaContrasena,
                this.lblConfirmarContrasena,
                this.txtConfirmarContrasena,
                this.lblContrasenaAdmin,
                this.txtContrasenaAdmin,
                this.lblMensaje,
                this.btnRecuperar,
                this.btnCancelar
            });

            this.Text = "Recuperar / Restablecer Contraseña";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ClientSize = new System.Drawing.Size(420, 433);
            this.AcceptButton = this.btnRecuperar;
            this.CancelButton = this.btnCancelar;
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstruccion;
        private System.Windows.Forms.Label lblUsuarioObjetivo;
        private System.Windows.Forms.TextBox txtUsuarioObjetivo;
        private System.Windows.Forms.Label lblNuevaContrasena;
        private System.Windows.Forms.TextBox txtNuevaContrasena;
        private System.Windows.Forms.Label lblConfirmarContrasena;
        private System.Windows.Forms.TextBox txtConfirmarContrasena;
        private System.Windows.Forms.Label lblContrasenaAdmin;
        private System.Windows.Forms.TextBox txtContrasenaAdmin;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Button btnRecuperar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
