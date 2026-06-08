using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using TaxisSMG.Datos;

namespace TaxisSMG.Vistas
{
    /// <summary>
    /// Diálogo para que un administrador restablezca la contraseña de cualquier usuario.
    /// </summary>
    public partial class FormRecuperarContrasena : Form
    {
        private readonly RepositorioUsuario _repoUsuario;

        public FormRecuperarContrasena()
        {
            _repoUsuario = new RepositorioUsuario();
            InitializeComponent();
            this.btnRecuperar.Click += BtnRecuperar_Click;
        }

        private void BtnRecuperar_Click(object? sender, EventArgs e)
        {
            string usuario     = txtUsuarioObjetivo.Text.Trim();
            string nuevaPass   = txtNuevaContrasena.Text;
            string confirmPass = txtConfirmarContrasena.Text;
            string adminPass   = txtContrasenaAdmin.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(nuevaPass) ||
                string.IsNullOrEmpty(confirmPass) || string.IsNullOrEmpty(adminPass))
            { MostrarError("Todos los campos son requeridos."); return; }

            if (nuevaPass != confirmPass)
            { MostrarError("Las contraseñas no coinciden."); return; }

            if (nuevaPass.Length < 4)
            { MostrarError("La nueva contraseña debe tener al menos 4 caracteres."); return; }

            try
            {
                // 1. Verificar contraseña del admin
                var adminUsuario = _repoUsuario.ObtenerPorUsuario("admin");
                if (adminUsuario == null)
                { MostrarError("No se encontró la cuenta de administrador."); return; }

                string hashAdmin = CalcularSHA256(adminPass);
                if (!hashAdmin.Equals(adminUsuario.ContrasenaHash, StringComparison.OrdinalIgnoreCase))
                { MostrarError("❌ Contraseña de administrador incorrecta."); return; }

                // 2. Buscar usuario objetivo
                var usuarioObjetivo = _repoUsuario.ObtenerPorUsuario(usuario);
                if (usuarioObjetivo == null)
                { MostrarError($"El usuario '{usuario}' no existe en el sistema."); return; }

                // 3. Actualizar contraseña
                string nuevoHash = CalcularSHA256(nuevaPass);
                _repoUsuario.ActualizarContrasena(usuarioObjetivo.Id, nuevoHash);

                MostrarExito($"✅ Contraseña de '{usuario}' restablecida correctamente.");
                btnRecuperar.Enabled = false;
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }
        }

        private static string CalcularSHA256(string texto)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
            var sb = new StringBuilder();
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        private void MostrarError(string msg)
        {
            lblMensaje.Text      = msg;
            lblMensaje.ForeColor = Color.FromArgb(220, 38, 38);
            lblMensaje.Visible   = true;
        }

        private void MostrarExito(string msg)
        {
            lblMensaje.Text      = msg;
            lblMensaje.ForeColor = Color.FromArgb(16, 185, 129);
            lblMensaje.Visible   = true;
        }

    }
}
