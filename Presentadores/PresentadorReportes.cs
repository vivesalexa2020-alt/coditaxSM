using System;
using System.Linq;
using PdfSharp.Fonts;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorReportes
    {
        private readonly ControlReportes _vista;
        private readonly RepositorioViaje _repoViaje;
        private readonly RepositorioTaxista _repoTaxista;
        private readonly RepositorioUsuario _repoUsuario;

        public PresentadorReportes(ControlReportes vista,
                                  RepositorioViaje repoViaje,
                                  RepositorioTaxista repoTaxista,
                                  RepositorioUsuario repoUsuario)
        {
            _vista = vista;
            _repoViaje = repoViaje;
            _repoTaxista = repoTaxista;
            _repoUsuario = repoUsuario;

            _vista.Load += (s, e) =>
            {
                _vista.AlBuscarReportes += OnBuscarReportes;
                _vista.AlLimpiarFiltros += OnLimpiarFiltros;
                _vista.AlGenerarPDF += OnGenerarReporte;
            };
        }

        public void Iniciar()
        {
            _vista.FechaInicioValue = DateTime.Today.AddDays(-7);
            _vista.FechaFinValue = DateTime.Today;

            CargarFiltros();
            CargarReportes();
        }

        private void CargarFiltros()
        {
            try
            {
                var taxistas = _repoTaxista.ObtenerTodos();
                var operadores = _repoUsuario.ObtenerTodos()
                    .Where(u => u.Rol == "Operador").ToList();
                _vista.CargarFiltros(taxistas, operadores);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar filtros: {ex.Message}", true);
            }
        }

        private void CargarReportes()
        {
            try
            {
                var viajes = _repoViaje.Filtrar(
                    _vista.FechaInicioValue,
                    _vista.FechaFinValue,
                    _vista.TaxistaSeleccionadoId,
                    null,
                    _vista.OperadorSeleccionadoId
                );

                _vista.CargarViajes(viajes);

                _vista.TotalViajes = viajes.Count;
                _vista.MontoTotal = viajes.Sum(v => v.TotalIngresos);
                _vista.Cancelaciones = viajes.Count(v => v.Estado == "Cancelado");

                var comisionPorcentaje = 0.15m;
                _vista.Comisiones = viajes
                    .Where(v => v.Estado == "Completado")
            .Sum(v => v.TotalIngresos * comisionPorcentaje);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al buscar reportes: {ex.Message}", true);
            }
        }

        private void OnBuscarReportes(object? sender, EventArgs e)
        {
            if (_vista.FechaInicioValue > _vista.FechaFinValue)
            {
                _vista.MostrarMensaje("La fecha de inicio no puede ser mayor que la fecha de fin.", true);
                return;
            }
            CargarReportes();
        }

        private void OnLimpiarFiltros(object? sender, EventArgs e)
        {
            _vista.FechaInicioValue = DateTime.Today.AddDays(-7);
            _vista.FechaFinValue = DateTime.Today;
            CargarFiltros();
            CargarReportes();
        }

        private void OnGenerarReporte(object? sender, EventArgs e)
        {
            var viajes = _vista.ViajesActuales;
            if (viajes == null || viajes.Count == 0)
            {
                _vista.MostrarMensaje("No hay datos para generar el reporte. Realice una búsqueda primero.", true);
                return;
            }

            try
            {
                GlobalFontSettings.FontResolver = new WindowsFontResolver();

                int completados = viajes.Count(x => x.Estado == "Completado");
                int cancelados = viajes.Count(x => x.Estado == "Cancelado");
                decimal montoTotal = viajes.Sum(x => x.TotalIngresos);
                decimal comisiones = viajes.Where(x => x.Estado == "Completado").Sum(x => x.TotalIngresos * 0.15m);

                using (var doc = new PdfSharp.Pdf.PdfDocument())
                {
                    doc.Info.Title = "Reporte de Viajes - TaxisSMG";
                    doc.Info.Subject = $"Periodo {_vista.FechaInicioValue:dd/MM/yyyy} - {_vista.FechaFinValue:dd/MM/yyyy}";

                    var page = doc.AddPage();
                    page.Width = PdfSharp.Drawing.XUnit.FromMillimeter(297);
                    page.Height = PdfSharp.Drawing.XUnit.FromMillimeter(210);

                    var fontTitulo = new PdfSharp.Drawing.XFont("Segoe UI", 16, PdfSharp.Drawing.XFontStyleEx.Bold);
                    var fontSubtitulo = new PdfSharp.Drawing.XFont("Segoe UI", 10, PdfSharp.Drawing.XFontStyleEx.Regular);
                    var fontNormal = new PdfSharp.Drawing.XFont("Segoe UI", 8, PdfSharp.Drawing.XFontStyleEx.Regular);
                    var fontHeader = new PdfSharp.Drawing.XFont("Segoe UI", 7.5, PdfSharp.Drawing.XFontStyleEx.Bold);
                    var fontResumen = new PdfSharp.Drawing.XFont("Segoe UI", 10, PdfSharp.Drawing.XFontStyleEx.Bold);

                    string[] headers = { "Folio", "Fecha", "Chofer", "Unidad", "Ruta", "Pax", "Ingresos", "Tarifa", "Estado", "Operador" };
                    int[] widths = { 55, 65, 100, 55, 100, 25, 55, 45, 65, 70 };

                    PdfSharp.Pdf.PdfPage pagina = doc.AddPage();
                    pagina.Width = PdfSharp.Drawing.XUnit.FromMillimeter(297);
                    pagina.Height = PdfSharp.Drawing.XUnit.FromMillimeter(210);
                    var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(pagina);
                    int y = 20;

                    void Encabezado()
                    {
                        gfx.DrawString("TAXIS SMG", fontTitulo, PdfSharp.Drawing.XBrushes.DarkBlue, new PdfSharp.Drawing.XPoint(20, y));
                        y += 25;
                        gfx.DrawString("Sistema de Gestion de Taxis", fontSubtitulo, PdfSharp.Drawing.XBrushes.Gray, new PdfSharp.Drawing.XPoint(20, y));
                        y += 20;
                        gfx.DrawString($"Periodo: {_vista.FechaInicioValue:dd/MM/yyyy} - {_vista.FechaFinValue:dd/MM/yyyy}    Generado: {DateTime.Now:dd/MM/yyyy HH:mm}", fontNormal, PdfSharp.Drawing.XBrushes.DarkGray, new PdfSharp.Drawing.XPoint(20, y));
                        y += 25;
                        gfx.DrawLine(PdfSharp.Drawing.XPens.DarkBlue, 20, y, 550, y);
                        y += 20;
                        gfx.DrawString("RESUMEN", fontSubtitulo, PdfSharp.Drawing.XBrushes.DarkSlateGray, new PdfSharp.Drawing.XPoint(20, y));
                        y += 22;
                        gfx.DrawString($"Viajes: {viajes.Count}", fontResumen, PdfSharp.Drawing.XBrushes.DodgerBlue, new PdfSharp.Drawing.XPoint(20, y));
                        gfx.DrawString($"Completados: {completados}", fontResumen, PdfSharp.Drawing.XBrushes.Green, new PdfSharp.Drawing.XPoint(160, y));
                        gfx.DrawString($"Cancelados: {cancelados}", fontResumen, PdfSharp.Drawing.XBrushes.Red, new PdfSharp.Drawing.XPoint(320, y));
                        gfx.DrawString($"Monto Total: ${montoTotal:N2}", fontResumen, PdfSharp.Drawing.XBrushes.DarkSlateGray, new PdfSharp.Drawing.XPoint(420, y));
                        y += 20;
                        gfx.DrawString($"Comisiones (15%): ${comisiones:N2}", fontResumen, PdfSharp.Drawing.XBrushes.Purple, new PdfSharp.Drawing.XPoint(20, y));
                        y += 25;
                        gfx.DrawLine(PdfSharp.Drawing.XPens.LightGray, 20, y, 550, y);
                        y += 15;
                        gfx.DrawString("DETALLE DE VIAJES", fontSubtitulo, PdfSharp.Drawing.XBrushes.DarkSlateGray, new PdfSharp.Drawing.XPoint(20, y));
                        y += 20;
                        int x = 20;
                        for (int i = 0; i < headers.Length; i++)
                        {
                            gfx.DrawString(headers[i], fontHeader, PdfSharp.Drawing.XBrushes.DarkSlateGray, new PdfSharp.Drawing.XRect(x, y, widths[i], 15), PdfSharp.Drawing.XStringFormats.TopLeft);
                            x += widths[i];
                        }
                        y += 16;
                        gfx.DrawLine(PdfSharp.Drawing.XPens.LightGray, 20, y, 550, y);
                        y += 5;
                    }

                    void NuevaPagina()
                    {
                        gfx.Dispose();
                        pagina = doc.AddPage();
                        pagina.Width = PdfSharp.Drawing.XUnit.FromMillimeter(297);
                        pagina.Height = PdfSharp.Drawing.XUnit.FromMillimeter(210);
                        gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(pagina);
                        y = 20;
                    }

                    Encabezado();

                    foreach (var v in viajes)
                    {
                        var colorEstado = v.Estado switch
                        {
                            "Completado" => PdfSharp.Drawing.XBrushes.Green,
                            "Cancelado" => PdfSharp.Drawing.XBrushes.Red,
                            "En Curso" => PdfSharp.Drawing.XBrushes.DodgerBlue,
                            _ => PdfSharp.Drawing.XBrushes.Gray
                        };

                        if (y > 185)
                        {
                            NuevaPagina();
                            Encabezado();
                        }

                        int x = 20;
                        gfx.DrawString((v.Folio.Length > 8 ? v.Folio[..8] : v.Folio), fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[0], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[0];
                        gfx.DrawString(v.FechaProgramada.ToString("dd/MM/yyyy"), fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[1], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[1];
                        gfx.DrawString((v.NombreTaxista.Length > 16 ? v.NombreTaxista[..16] : v.NombreTaxista), fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[2], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[2];
                        gfx.DrawString(v.PlacaVehiculo, fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[3], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[3];
                        gfx.DrawString((v.RutaDestinoFinal.Length > 16 ? v.RutaDestinoFinal[..16] : v.RutaDestinoFinal), fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[4], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[4];
                        gfx.DrawString(v.TotalPasajeros.ToString(), fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[5], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[5];
                        gfx.DrawString($"${v.TotalIngresos:N2}", fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[6], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[6];
                        gfx.DrawString($"${v.Tarifa:N2}", fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[7], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[7];
                        gfx.DrawString(v.Estado, fontNormal, colorEstado, new PdfSharp.Drawing.XRect(x, y, widths[8], 12), PdfSharp.Drawing.XStringFormats.TopLeft); x += widths[8];
                        gfx.DrawString(v.NombreOperador, fontNormal, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(x, y, widths[9], 12), PdfSharp.Drawing.XStringFormats.TopLeft);
                        y += 14;
                    }

                    gfx.Dispose();

                    string fileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    string filePath = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                    doc.Save(filePath);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                    _vista.MostrarMensaje($"PDF generado: {filePath}");
                }
            }
            catch (Exception ex)
            {
                string msg = $"Error al generar PDF: {ex.Message}";
                if (ex.InnerException != null)
                    msg += $"\nDetalle: {ex.InnerException.Message}";
                _vista.MostrarMensaje(msg, true);
            }
        }

    }
}
