using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TaxisSMG.Vistas
{
    public partial class ControlLogin : UserControl, ILoginVista
    {
        private Color _colorBase = Color.FromArgb(37, 99, 235);
        private Color _colorHover = Color.FromArgb(29, 78, 216);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_LEFTMARGIN = 0x1;

        public ControlLogin()
        {
            InitializeComponent();
            ConfigurarEventos();
            CargarFondo();
            SendMessage(txtUsuario.Handle, EM_SETMARGINS, (IntPtr)EC_LEFTMARGIN, (IntPtr)32);
            SendMessage(txtContrasena.Handle, EM_SETMARGINS, (IntPtr)EC_LEFTMARGIN, (IntPtr)32);

            panelCard.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int r = 12;
                var rect = panelCard.ClientRectangle;
                using var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
                path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
                path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();
                using var border = new Pen(Color.FromArgb(40, 30, 41, 59), 1);
                g.DrawPath(border, path);
                using var topBar = new LinearGradientBrush(
                    new Point(rect.X + r, rect.Y),
                    new Point(rect.Right - r, rect.Y),
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129));
                g.FillRectangle(topBar, rect.X + r, rect.Y, rect.Width - r * 2, 4);
            };
            panelCard.Resize += (s, e) =>
            {
                using var regionPath = new GraphicsPath();
                int rad = 12;
                var rRect = panelCard.ClientRectangle;
                regionPath.AddArc(rRect.X, rRect.Y, rad * 2, rad * 2, 180, 90);
                regionPath.AddArc(rRect.Right - rad * 2, rRect.Y, rad * 2, rad * 2, 270, 90);
                regionPath.AddArc(rRect.Right - rad * 2, rRect.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
                regionPath.AddArc(rRect.X, rRect.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
                regionPath.CloseFigure();
                panelCard.Region = new Region(regionPath);
                panelCard.Invalidate();
            };
        }

        private void CargarFondo()
        {
            var ruta = Path.Combine(Application.StartupPath, "assets", "imgs", "smg.jpg");
            if (File.Exists(ruta))
            {
                layoutPrincipal.BackgroundImage = Image.FromFile(ruta);
                layoutPrincipal.BackgroundImageLayout = ImageLayout.Stretch;
                panelCard.BackColor = Color.FromArgb(215, 255, 255, 255);
            }
            else
            {
                layoutPrincipal.Paint += (s, e) =>
                {
                    using var brush = new LinearGradientBrush(
                        layoutPrincipal.ClientRectangle,
                        Color.FromArgb(30, 58, 138),
                        Color.FromArgb(15, 23, 42),
                        LinearGradientMode.Vertical);
                    e.Graphics.FillRectangle(brush, layoutPrincipal.ClientRectangle);
                };
            }
        }

        public string UsuarioText    => txtUsuario.Text.Trim();
        public string ContrasenaText => txtContrasena.Text;

        public event EventHandler? AlIntentarIniciarSesion;
        public event EventHandler? AlRecuperarContrasena;

        private void ConfigurarEventos()
        {
            btnIngresar.MouseEnter += (s, e) =>
            {
                btnIngresar.BackColor = _colorHover;
                btnIngresar.FlatAppearance.BorderSize = 0;
            };
            btnIngresar.MouseLeave += (s, e) => btnIngresar.BackColor = _colorBase;
            btnIngresar.MouseDown += (s, e) => btnIngresar.BackColor = Color.FromArgb(22, 60, 176);

            txtUsuario.GotFocus += (s, e) => txtUsuario.BackColor = Color.White;
            txtUsuario.LostFocus += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtUsuario.Text))
                    txtUsuario.BackColor = Color.FromArgb(241, 245, 249);
            };
            txtContrasena.GotFocus += (s, e) => txtContrasena.BackColor = Color.White;
            txtContrasena.LostFocus += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtContrasena.Text))
                    txtContrasena.BackColor = Color.FromArgb(241, 245, 249);
            };

            txtUsuario.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) btnIngresar.PerformClick(); };
            txtContrasena.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) btnIngresar.PerformClick(); };

            lnkRecuperarContrasena.MouseEnter += (s, e) => lnkRecuperarContrasena.LinkColor = Color.FromArgb(37, 99, 235);
            lnkRecuperarContrasena.MouseLeave += (s, e) => lnkRecuperarContrasena.LinkColor = Color.FromArgb(100, 116, 139);
            lnkRecuperarContrasena.LinkClicked += (s, e) =>
                AlRecuperarContrasena?.Invoke(this, EventArgs.Empty);
        }

        public void MostrarMensaje(string mensaje, bool esError = true)
        {
            lblError.Text      = mensaje;
            lblError.ForeColor = esError ? Color.FromArgb(239, 68, 68) : Color.FromArgb(16, 185, 129);
            lblError.Visible   = true;
        }

        public void LimpiarCampos()
        {
            txtUsuario.Clear();
            txtContrasena.Clear();
            lblError.Visible = false;
            txtUsuario.BackColor = Color.FromArgb(241, 245, 249);
            txtContrasena.BackColor = Color.FromArgb(241, 245, 249);
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsuarioText) || string.IsNullOrWhiteSpace(ContrasenaText))
            { MostrarMensaje("Por favor, llene todos los campos."); return; }
            AlIntentarIniciarSesion?.Invoke(this, EventArgs.Empty);
        }
    }
}
