using System;
using System.Collections.Generic;
using System.Linq;
using TaxisSMG.Vistas;
using TaxisSMG.Datos;
using TaxisSMG.Modelos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorDashboard
    {
        private readonly IDashboardVista _vista;
        private readonly Usuario _usuario;
        private readonly RepositorioTurno _repoTurno;
        private Turno? _turnoActivo;

        public PresentadorDashboard(IDashboardVista vista, Usuario usuario)
        {
            _vista = vista;
            _usuario = usuario;
            _repoTurno = new RepositorioTurno();

            _vista.AlIniciarTurno += OnIniciarTurno;
            CargarDashboard();
        }

        private void OnIniciarTurno(object? sender, EventArgs e)
        {
            try
            {
                if (_turnoActivo != null && _turnoActivo.Activo)
                {
                    _vista.MostrarMensaje("Ya tienes un turno activo.", true);
                    return;
                }

                int id = _repoTurno.IniciarTurno(_usuario.Id);
                _turnoActivo = new Turno
                {
                    Id = id,
                    OperadorId = _usuario.Id,
                    NombreOperador = _usuario.NombreCompleto,
                    FechaInicio = DateTime.Now,
                    Activo = true
                };
                _vista.MostrarEstadoTurno(
                    $"Turno iniciado a las {_turnoActivo.FechaInicio:HH:mm}",
                    true);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al iniciar turno: {ex.Message}", true);
            }
        }

        private void CargarDashboard()
        {
            try
            {
                _vista.ConfigurarModo(_usuario.Rol);

                if (_usuario.Rol == "Operador")
                {
                    _turnoActivo = _repoTurno.ObtenerActivoPorOperador(_usuario.Id);
                    if (_turnoActivo != null)
                    {
                        _vista.MostrarEstadoTurno(
                            $"Turno activo desde las {_turnoActivo.FechaInicio:HH:mm}",
                            true);
                    }
                    else
                    {
                        _vista.MostrarEstadoTurno(
                            "No hay turno activo. Inicia tu turno para comenzar la jornada.",
                            false);
                    }
                }

                var repoViaje = new RepositorioViaje();
                var repoTaxista = new RepositorioTaxista();

                var viajesHoy = repoViaje.ObtenerPorFiltro("hoy").ToList();
                var viajesCompletados = viajesHoy.Count(v => v.Estado == "Completado");
                var viajesProgramados = viajesHoy.Count(v => v.Estado == "Programado");
                var viajesEnCurso = viajesHoy.Count(v => v.Estado == "En Curso");
                var (_, _, ingresosHoy) = repoViaje.ObtenerResumenHoy();

                _vista.MostrarViajesCompletadosHoy(viajesCompletados);

                int choferesActivos = repoTaxista.ObtenerTodos(soloActivos: true).Count;
                _vista.MostrarIngresosHoy(ingresosHoy);
                _vista.MostrarChoferesActivos(choferesActivos);

                if (_usuario.Rol == "Operador")
                {
                    _vista.MostrarViajesProgramadosHoy(viajesProgramados);
                    _vista.MostrarViajesEnCurso(viajesEnCurso);
                }

                var (conteos, etiquetas) = repoViaje.ObtenerViajesPorSemana();
                _vista.MostrarGraficaSemanal(conteos, etiquetas);

                var alertas = new List<(string mensaje, bool esAdvertencia)>();

                if (_usuario.Rol == "Operador")
                {
                    if (viajesProgramados > 0)
                        alertas.Add(($"{viajesProgramados} viaje(s) pendientes por despachar", true));
                    if (viajesEnCurso > 0)
                        alertas.Add(($"{viajesEnCurso} viaje(s) en curso ahora mismo", false));

                    var sinChofer = viajesHoy.Count(v => string.IsNullOrEmpty(v.NombreTaxista));
                    if (sinChofer > 0)
                        alertas.Add(($"{sinChofer} viaje(s) sin chofer asignado", true));
                }
                else
                {
                    var taxistasInactivos = repoTaxista.ObtenerTodos().Count(t => !t.Activo);
                    if (taxistasInactivos > 0)
                        alertas.Add(($"{taxistasInactivos} chofer(es) están marcados como inactivos", true));
                }

                _vista.MostrarAlertas(alertas);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"No se pudieron cargar los datos del dashboard: {ex.Message}", true);
            }
        }
    }
}
