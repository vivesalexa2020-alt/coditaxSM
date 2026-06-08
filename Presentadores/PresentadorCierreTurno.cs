using System;
using System.Collections.Generic;
using System.Linq;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;
using TaxisSMG.Vistas;

namespace TaxisSMG.Presentadores
{
    public class PresentadorCierreTurno
    {
        private readonly ICierreTurnoVista _vista;
        private readonly RepositorioViaje _repositorioViaje;
        private readonly RepositorioTurno _repositorioTurno;
        private readonly RepositorioRegistroUnidad _repositorioRegistro;
        private readonly RepositorioUsuario _repositorioUsuario;
        private readonly RepositorioPaqueteria _repositorioPaqueteria;
        private readonly Usuario _usuarioActual;
        private Turno? _turnoActual;

        public PresentadorCierreTurno(ICierreTurnoVista vista,
                                       RepositorioViaje repositorioViaje,
                                       RepositorioTurno repositorioTurno,
                                       RepositorioRegistroUnidad repositorioRegistro,
                                       RepositorioUsuario repositorioUsuario,
                                       RepositorioPaqueteria repositorioPaqueteria,
                                       Usuario usuarioActual)
        {
            _vista = vista;
            _repositorioViaje = repositorioViaje;
            _repositorioTurno = repositorioTurno;
            _repositorioRegistro = repositorioRegistro;
            _repositorioUsuario = repositorioUsuario;
            _repositorioPaqueteria = repositorioPaqueteria;
            _usuarioActual = usuarioActual;

            _vista.AlCerrarTurno += OnCerrarTurno;
            _vista.AlActualizar += OnActualizar;
            _vista.AlFiltrarHistorial += OnFiltrarHistorial;
            _vista.AlExportarHistorial += OnExportarHistorial;
        }

        public void Iniciar()
        {
            if (_usuarioActual.Rol == "Administrador")
            {
                IniciarModoAdmin();
            }
            else
            {
                IniciarModoOperador();
            }
        }

        private void IniciarModoOperador()
        {
            _vista.MostrarPanelOperador(true);
            try
            {
                InicializarTurno();
                CargarDatosTurno();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al iniciar turno: {ex.Message}", true);
            }
        }

        private void IniciarModoAdmin()
        {
            _vista.MostrarPanelAdmin(true);
            CargarOperadores();
            CargarHistorial();
        }

        private void CargarOperadores()
        {
            try
            {
                var operadores = _repositorioUsuario.ObtenerTodos()
                    .Where(u => u.Rol == "Operador").ToList();
                _vista.CargarSelectorOperadores(operadores);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar operadores: {ex.Message}", true);
            }
        }

        private void CargarHistorial()
        {
            try
            {
                var turnos = _repositorioTurno.ObtenerTodos(
                    _vista.FechaDesdeHistorial,
                    _vista.FechaHastaHistorial,
                    _vista.OperadorFiltroHistorial);

                foreach (var t in turnos)
                    t.TotalUnidades = _repositorioRegistro.ObtenerPorTurno(t.Id).Count;

                _vista.CargarHistorialTurnos(turnos);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar historial: {ex.Message}", true);
            }
        }

        private void InicializarTurno()
        {
            _turnoActual = _repositorioTurno.ObtenerActivoPorOperador(_usuarioActual.Id);

            if (_turnoActual == null)
            {
                int id = _repositorioTurno.IniciarTurno(_usuarioActual.Id);
                _turnoActual = new Turno
                {
                    Id = id,
                    OperadorId = _usuarioActual.Id,
                    NombreOperador = _usuarioActual.NombreCompleto,
                    FechaInicio = DateTime.Now,
                    Activo = true
                };
            }

            double horas = _turnoActual.Activo
                ? (DateTime.Now - _turnoActual.FechaInicio).TotalHours
                : _turnoActual.FechaFin.HasValue
                    ? (_turnoActual.FechaFin.Value - _turnoActual.FechaInicio).TotalHours
                    : 0;

            _vista.MostrarInfoTurno(_turnoActual.NombreOperador, _turnoActual.FechaInicio,
                _turnoActual.FechaFin, _turnoActual.Activo, Math.Round(horas, 1));
        }

        private void CargarDatosTurno()
        {
            try
            {
                var viajesHoy = _repositorioViaje.ObtenerPorFiltro("hoy");

                int viajesAsignados = viajesHoy.Count;
                int viajesCompletados = viajesHoy.Count(v => v.Estado == "Completado");
                int viajesCancelados = viajesHoy.Count(v => v.Estado == "Cancelado");
                int viajesPendientes = viajesHoy.Count(v => v.Estado == "Programado" || v.Estado == "En Curso");

                var paquetesHoy = _repositorioPaqueteria.ObtenerTodos()
                    .Where(p => p.FechaEnvio.Date == DateTime.Today).ToList();
                int paquetesRegistrados = paquetesHoy.Count;
                int paquetesEntregados = paquetesHoy.Count(p => p.Estado == "Entregado");

                int totalPasajeros = viajesHoy.Sum(v => v.TotalPasajeros);
                decimal totalIngresos = viajesHoy.Sum(v => v.TotalIngresos);

                _vista.MostrarResumen(viajesAsignados, viajesCompletados, viajesCancelados,
                    viajesPendientes, totalPasajeros, totalIngresos,
                    paquetesRegistrados, paquetesEntregados,
                    DateTime.Now.ToString("dd/MM/yyyy"));
                _vista.CargarViajesTurno(viajesHoy);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar datos del turno: {ex.Message}", true);
            }
        }

        private void OnActualizar(object? sender, EventArgs e)
        {
            if (_usuarioActual.Rol == "Administrador")
            {
                CargarHistorial();
            }
            else
            {
                CargarDatosTurno();
            }
        }

        private void OnFiltrarHistorial(object? sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void OnExportarHistorial(object? sender, EventArgs e)
        {
            try
            {
                var turnos = _repositorioTurno.ObtenerTodos(
                    _vista.FechaDesdeHistorial,
                    _vista.FechaHastaHistorial,
                    _vista.OperadorFiltroHistorial);

                foreach (var t in turnos)
                    t.TotalUnidades = _repositorioRegistro.ObtenerPorTurno(t.Id).Count;

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("=== TAXISMG - Historial de Turnos ===");
                sb.AppendLine($"Periodo: {_vista.FechaDesdeHistorial:dd/MM/yyyy} - {_vista.FechaHastaHistorial:dd/MM/yyyy}");
                sb.AppendLine();
                sb.AppendLine($"{"Operador",-20} {"Inicio",-16} {"Fin",-16} {"Duracion",-8} {"Estado",-8} {"Unidades",-8} {"Ingresos",-12} {"Viajes",-6} {"Pasaj.",-6} Paq.");
                sb.AppendLine(new string('-', 120));
                foreach (var t in turnos)
                {
                    string duracion = t.FechaFin.HasValue ? $"{((t.FechaFin.Value - t.FechaInicio).TotalHours):F1}h" : "En curso";
                    string estado = t.Activo ? "Activo" : "Cerrado";
                    string fin = t.FechaFin?.ToString("dd/MM/yyyy HH:mm") ?? "--";
                    sb.AppendLine($"{t.NombreOperador,-20} {t.FechaInicio:dd/MM/yyyy HH:mm,-16} {fin,-16} {duracion,-8} {estado,-8} {t.TotalUnidades,-8} {t.TotalIngresos,10:F2}  {t.TotalViajes,-6} {t.TotalPasajeros,-6} {t.TotalPaquetes}");
                }
                sb.AppendLine();
                sb.AppendLine($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}");

                string fileName = $"Historial_Turnos_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                System.IO.File.WriteAllText(filePath, sb.ToString());
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });

                _vista.MostrarMensaje($"Reporte generado: {filePath}");
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al exportar: {ex.Message}", true);
            }
        }

        private void OnCerrarTurno(object? sender, EventArgs e)
        {
            try
            {
                var viajesHoy = _repositorioViaje.ObtenerPorFiltro("hoy");
                var viajesPendientes = viajesHoy.Where(v => v.Estado == "Programado" || v.Estado == "En Curso").ToList();

                if (viajesPendientes.Any())
                {
                    foreach (var viaje in viajesPendientes)
                        _repositorioViaje.ActualizarEstado(viaje.Id, "Completado");

                    _vista.MostrarMensaje("Viajes pendientes completados y turno cerrado.", false);
                }
                else
                {
                    _vista.MostrarMensaje("Turno cerrado correctamente. No habia viajes pendientes.", false);
                }

                if (_turnoActual != null && _turnoActual.Activo)
                {
                    int totalViajes = viajesHoy.Count;
                    int totalPasajeros = viajesHoy.Sum(v => v.TotalPasajeros);
                    decimal totalIngresos = viajesHoy.Sum(v => v.TotalIngresos);
                    var paquetesHoy = _repositorioPaqueteria.ObtenerTodos()
                        .Where(p => p.FechaEnvio.Date == DateTime.Today).ToList();
                    int totalPaquetes = paquetesHoy.Count;

                    _repositorioTurno.CerrarTurno(_turnoActual.Id, totalIngresos, totalViajes, totalPasajeros, totalPaquetes);
                    _turnoActual.Activo = false;
                    _turnoActual.FechaFin = DateTime.Now;
                    double horas = (_turnoActual.FechaFin.Value - _turnoActual.FechaInicio).TotalHours;
                    _vista.MostrarInfoTurno(_turnoActual.NombreOperador, _turnoActual.FechaInicio,
                        _turnoActual.FechaFin, false, Math.Round(horas, 1));
                }

                CargarDatosTurno();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cerrar el turno: {ex.Message}", true);
            }
        }
    }
}
