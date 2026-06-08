using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TaxisSMG.Vistas
{
    public partial class ControlDashboard : UserControl, IDashboardVista
    {
        private int[] _datosGrafica = Array.Empty<int>();

        public event EventHandler? AlIniciarTurno;

        public ControlDashboard()
        {
            InitializeComponent();
            btnIniciarTurno.Click += (s, e) => AlIniciarTurno?.Invoke(this, EventArgs.Empty);

            btnIniciarTurno.MouseEnter += (s, e) => btnIniciarTurno.BackColor = Color.FromArgb(100, 5, 25);
            btnIniciarTurno.MouseLeave += (s, e) => btnIniciarTurno.BackColor = Color.FromArgb(130, 10, 35);
        }

        public void MostrarEstadoTurno(string texto, bool turnoActivo)
        {
            panelTurno.Visible = true;
            lblEstadoTurno.Text = texto;
            btnIniciarTurno.Visible = !turnoActivo;

            if (turnoActivo)
            {
                panelTurno.BackColor = Color.FromArgb(236, 253, 245);
                lblEstadoTurno.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else
            {
                panelTurno.BackColor = Color.FromArgb(255, 247, 237);
                lblEstadoTurno.ForeColor = Color.FromArgb(180, 83, 9);
            }
        }

        public void MostrarIngresosHoy(decimal ingresos)
        {
            lblNumeroIngresos.Text = ingresos.ToString("C2");
        }

        public void MostrarViajesCompletadosHoy(int cantidad)
        {
            lblNumeroViajes.Text = cantidad.ToString();
        }

        public void MostrarChoferesActivos(int cantidad)
        {
            lblNumeroChoferes.Text = cantidad.ToString();
        }

        public void MostrarViajesProgramadosHoy(int cantidad)
        {
            lblNumeroProgramados.Text = cantidad.ToString();
        }

        public void MostrarViajesEnCurso(int cantidad)
        {
            lblNumeroEnCurso.Text = cantidad.ToString();
        }

        public void ConfigurarModo(string rol)
        {
            if (rol == "Operador")
            {
                lblBienvenida.Text = "Inicio - Operador de Despacho";
                lblSubtitulo.Text = "Resumen operativo del día";
                lblTituloIngresos.Text = "Ingresos del Día";
                lblTituloProgramados.Text = "Viajes Pendientes";
                cardIngresos.Visible = true;
                cardViajes.Visible = true;
                cardChoferes.Visible = true;
                cardProgramados.Visible = true;
                cardEnCurso.Visible = true;
            }
            else
            {
                lblBienvenida.Text = "Panel de Control";
                lblSubtitulo.Text = "Resumen del día";
                cardIngresos.Visible = true;
                cardViajes.Visible = true;
                cardChoferes.Visible = true;
                cardProgramados.Visible = false;
                cardEnCurso.Visible = false;
            }
        }

        public void MostrarGraficaSemanal(int[] viajesPorDia, string[] etiquetas)
        {
            _datosGrafica = viajesPorDia;
            picGrafica.Invalidate();
        }

        public void MostrarAlertas(List<(string mensaje, bool esAdvertencia)> alertas)
        {
            flowAlertas.Controls.Clear();

            if (alertas.Count == 0)
            {
                var lbl = new Label
                {
                    Text = "✅ No hay alertas pendientes",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(16, 185, 129),
                    AutoSize = true,
                    Padding = new Padding(10, 8, 10, 8)
                };
                flowAlertas.Controls.Add(lbl);
                return;
            }

            foreach (var (mensaje, esAdvertencia) in alertas)
            {
                var panelAlerta = new Panel
                {
                    BackColor = esAdvertencia ? Color.FromArgb(255, 247, 237) : Color.FromArgb(254, 242, 242),
                    Width = flowAlertas.ClientSize.Width - 5,
                    Height = 40,
                    Margin = new Padding(0, 0, 0, 4)
                };

                var icono = new Label
                {
                    Text = esAdvertencia ? "⚠️" : "❌",
                    Font = new Font("Segoe UI", 14F),
                    Location = new Point(10, 8),
                    AutoSize = true
                };

                var texto = new Label
                {
                    Text = mensaje,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = esAdvertencia ? Color.FromArgb(180, 83, 9) : Color.FromArgb(185, 28, 28),
                    Location = new Point(40, 9),
                    AutoSize = true
                };

                panelAlerta.Controls.Add(icono);
                panelAlerta.Controls.Add(texto);
                flowAlertas.Controls.Add(panelAlerta);
            }
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, "Dashboard", MessageBoxButtons.OK,
                esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        private void picGrafica_Paint(object? sender, PaintEventArgs e)
        {
            if (_datosGrafica.Length == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int ancho = picGrafica.ClientSize.Width;
            int alto = picGrafica.ClientSize.Height;

            int margenIzq = 40;
            int margenDer = 20;
            int margenSup = 20;
            int margenInf = 40;

            int areaAncho = ancho - margenIzq - margenDer;
            int areaAlto = alto - margenSup - margenInf;

            int maxValor = 1;
            foreach (var v in _datosGrafica)
                if (v > maxValor) maxValor = v;

            int n = _datosGrafica.Length;
            int barWidth = Math.Max(30, (areaAncho / n) - 20);
            int gap = (areaAncho - barWidth * n) / (n + 1);

            // Draw horizontal grid lines
            using var penGrid = new Pen(Color.FromArgb(226, 232, 240), 1);
            for (int i = 0; i <= 4; i++)
            {
                int y = margenSup + areaAlto - (areaAlto * i / 4);
                g.DrawLine(penGrid, margenIzq, y, ancho - margenDer, y);

                var valorLabel = (maxValor * i / 4).ToString();
                var fontSize = g.MeasureString(valorLabel, Font);
                g.DrawString(valorLabel, new Font("Segoe UI", 8F),
                    Brushes.Gray, margenIzq - fontSize.Width - 4, y - fontSize.Height / 2);
            }

            // Draw bars
            for (int i = 0; i < n; i++)
            {
                int x = margenIzq + gap + i * (barWidth + gap);
                int barHeight = (int)((double)_datosGrafica[i] / maxValor * areaAlto);
                if (_datosGrafica[i] == 0) continue;
                if (barHeight < 1) barHeight = 1;
                int y = margenSup + areaAlto - barHeight;

                using var brush = new LinearGradientBrush(
                    new Rectangle(x, y, barWidth, barHeight),
                    Color.FromArgb(59, 130, 246),
                    Color.FromArgb(37, 99, 235),
                    LinearGradientMode.Vertical);

                using var path = new GraphicsPath();
                int radius = 4;
                path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
                path.AddArc(x + barWidth - radius * 2, y, radius * 2, radius * 2, 270, 90);
                path.AddLine(x + barWidth, y + radius, x + barWidth, y + barHeight);
                path.AddLine(x + barWidth, y + barHeight, x, y + barHeight);
                path.AddLine(x, y + barHeight, x, y + radius);
                path.CloseFigure();

                g.FillPath(brush, path);

                // Draw value on top
                if (_datosGrafica[i] > 0)
                {
                    var valStr = _datosGrafica[i].ToString();
                    var valSize = g.MeasureString(valStr, new Font("Segoe UI", 9F, FontStyle.Bold));
                    g.DrawString(valStr, new Font("Segoe UI", 9F, FontStyle.Bold),
                        Brushes.Gray, x + barWidth / 2 - valSize.Width / 2, y - valSize.Height - 2);
                }
            }

            // Draw day labels
            string[] dias = { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };
            int startIdx = (int)DateTime.Today.DayOfWeek == 0 ? 6 : (int)DateTime.Today.DayOfWeek - 1;
            int offset = startIdx - 6;
            for (int i = 0; i < n; i++)
            {
                int x = margenIzq + gap + i * (barWidth + gap);
                int dayIdx = ((startIdx - 6 + i) % 7 + 7) % 7;
                var diaStr = dias[dayIdx];
                var diaSize = g.MeasureString(diaStr, new Font("Segoe UI", 9F));
                g.DrawString(diaStr, new Font("Segoe UI", 9F),
                    Brushes.DimGray, x + barWidth / 2 - diaSize.Width / 2,
                    alto - margenInf + 10);

                // Draw date below day label
                var fecha = DateTime.Today.AddDays(-6 + i);
                var fechaStr = fecha.ToString("dd/MM");
                var fechaSize = g.MeasureString(fechaStr, new Font("Segoe UI", 7F));
                g.DrawString(fechaStr, new Font("Segoe UI", 7F),
                    Brushes.Gray, x + barWidth / 2 - fechaSize.Width / 2,
                    alto - margenInf + 25);
            }
        }
    }
}
