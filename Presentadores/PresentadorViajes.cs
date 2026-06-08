using System;
using System.Collections.Generic;
using TaxisSMG.Datos;
using TaxisSMG.Modelos;
using TaxisSMG.Vistas;

namespace TaxisSMG.Presentadores
{
    public class PresentadorViajes
    {
        private readonly IViajesVista _vista;
        private readonly RepositorioViaje _repoViaje;
        private readonly RepositorioPasajeroViaje _repoPasajero;
        private readonly RepositorioTaxista _repoTaxista;
        private readonly RepositorioVehiculo _repoVehiculo;
        private readonly RepositorioRuta _repoRuta;
        private readonly string _rol;
        private List<Taxista> _taxistas = new();

        public PresentadorViajes(IViajesVista vista, RepositorioViaje repoViaje,
            RepositorioPasajeroViaje repoPasajero, RepositorioTaxista repoTaxista,
            RepositorioVehiculo repoVehiculo, RepositorioRuta repoRuta,
            string rol = "Administrador")
        {
            _vista = vista;
            _repoViaje = repoViaje;
            _repoPasajero = repoPasajero;
            _repoTaxista = repoTaxista;
            _repoVehiculo = repoVehiculo;
            _repoRuta = repoRuta;
            _rol = rol;

            _vista.ConfigurarModoSimplificado(rol == "Operador");

            _vista.AlNuevoViaje         += OnNuevoViaje;
            _vista.AlGuardarViaje       += OnGuardarViaje;
            _vista.AlCancelarFormulario += (s, e) => _vista.OcultarFormulario();
            _vista.AlFiltrar            += (s, e) => CargarListaViajes();
            _vista.AlAgregarPasajero    += (s, e) => _vista.AgregarFilaPasajero();
            _vista.AlQuitarPasajero     += (s, e) => _vista.QuitarFilaPasajeroSeleccionada();
            _vista.AlEditarViaje        += OnEditarViaje;
            _vista.AlEliminarViaje      += OnEliminarViaje;
            _vista.AlTaxistaCambiado    += OnTaxistaCambiado;
        }

        public void Iniciar()
        {
            CargarSelectores();
            CargarListaViajes();
        }

        private void CargarSelectores()
        {
            try
            {
                _taxistas = _repoTaxista.ObtenerTodos(soloActivos: true);
                var vehiculos = _repoVehiculo.ObtenerTodos(soloActivos: true);
                var rutas = _repoRuta.ObtenerTodos();
                _vista.CargarSelectores(_taxistas, vehiculos, rutas);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar catálogos: {ex.Message}", true);
            }
        }

        private void CargarListaViajes()
        {
            try
            {
                var viajes = _repoViaje.ObtenerPorFiltro(_vista.FiltroActual);
                _vista.CargarListaViajes(viajes);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar viajes: {ex.Message}", true);
            }
        }

        private void OnNuevoViaje(object? sender, EventArgs e)
        {
            try
            {
                int contador = _repoViaje.ContarPorFecha(DateTime.Today) + 1;
                string folio = $"VJ-{DateTime.Today:yyyyMMdd}-{contador:D3}";

                _vista.LimpiarFormulario();
                _vista.ModoEdicion = false;
                _vista.ViajeEditandoId = 0;
                _vista.FolioViaje = folio;
                _vista.EstadoSeleccionado = "Programado";
                _vista.FechaProgramadaValue = DateTime.Today;
                _vista.HoraProgramadaValue = TimeSpan.FromHours(8);
                AsignarAutomaticamente();
                _vista.MostrarFormulario();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al preparar nuevo viaje: {ex.Message}", true);
            }
        }

        private void AsignarAutomaticamente()
        {
            try
            {
                var fechaHoy = DateTime.Today;
                var conteoTaxistas = _repoViaje.ObtenerConteoViajesPorTaxista(fechaHoy);
                var conteoVehiculos = _repoViaje.ObtenerConteoViajesPorVehiculo(fechaHoy);
                var (taxistasRutaLarga, vehiculosRutaLarga) = _repoViaje.ObtenerIdsRutaLargaHoy();

                if (_vista is ControlViajes ctrl && ctrl.Controls.Find("cmbTaxistasForm", true).FirstOrDefault() is System.Windows.Forms.ComboBox cmbTax)
                {
                    int mejorTaxista = 0;
                    int menorCarga = int.MaxValue;
                    foreach (var item in cmbTax.Items)
                    {
                        if (cmbTax.ValueMember != null)
                        {
                            var prop = item.GetType().GetProperty("Id") ?? item.GetType().GetProperty("Value");
                            if (prop == null) continue;
                            var val = prop.GetValue(item);
                            int id = val is int i ? i : 0;
                            if (id == 0) continue;
                            if (taxistasRutaLarga.Contains(id)) continue;
                            int carga = conteoTaxistas.TryGetValue(id, out int c) ? c : 0;
                            if (carga < menorCarga)
                            {
                                menorCarga = carga;
                                mejorTaxista = id;
                            }
                        }
                    }
                    if (mejorTaxista > 0) cmbTax.SelectedValue = mejorTaxista;
                }

                if (_vista is ControlViajes ctrl2 && ctrl2.Controls.Find("cmbVehiculosForm", true).FirstOrDefault() is System.Windows.Forms.ComboBox cmbVeh)
                {
                    int mejorVehiculo = 0;
                    int menorCarga = int.MaxValue;
                    foreach (var item in cmbVeh.Items)
                    {
                        if (cmbVeh.ValueMember != null)
                        {
                            var prop = item.GetType().GetProperty("Id") ?? item.GetType().GetProperty("Value");
                            if (prop == null) continue;
                            var val = prop.GetValue(item);
                            int id = val is int i ? i : 0;
                            if (vehiculosRutaLarga.Contains(id)) continue;
                            int carga = conteoVehiculos.TryGetValue(id, out int c) ? c : 0;
                            if (carga < menorCarga)
                            {
                                menorCarga = carga;
                                mejorVehiculo = id;
                            }
                        }
                    }
                    if (mejorVehiculo > 0) cmbVeh.SelectedValue = mejorVehiculo;
                }
            }
            catch
            {
                // Si falla la asignación automática, se deja el valor por defecto
            }
        }

        private void OnTaxistaCambiado(object? sender, EventArgs e)
        {
            if (_vista.TaxistaSeleccionadoId <= 0) return;

            var taxista = _taxistas.Find(t => t.Id == _vista.TaxistaSeleccionadoId);
            if (taxista == null) return;

            try
            {
                var vehiculos = _repoVehiculo.ObtenerDisponibles(taxista.NombreCompleto,
                    _vista.FechaProgramadaValue, _vista.HoraProgramadaValue);
                if (vehiculos.Count == 0)
                {
                    vehiculos = _repoVehiculo.ObtenerDisponibles(null,
                        _vista.FechaProgramadaValue, _vista.HoraProgramadaValue);
                }
                _vista.FiltrarVehiculos(vehiculos);
            }
            catch
            {
            }
        }

        private void OnEditarViaje(object? sender, EventArgs e)
        {
            var viajeSel = _vista.ObtenerViajeSeleccionado();
            if (viajeSel == null) return;

            try
            {
                var viajeCompleto = _repoViaje.ObtenerPorId(viajeSel.Id);
                if (viajeCompleto == null) return;

                _vista.LimpiarFormulario();
                _vista.ModoEdicion = true;
                _vista.ViajeEditandoId = viajeCompleto.Id;

                _vista.FolioViaje = viajeCompleto.Folio;
                _vista.FechaProgramadaValue = viajeCompleto.FechaProgramada;
                _vista.HoraProgramadaValue = viajeCompleto.HoraProgramada;
                
                // Estos selectores asumen que el valor existe en el combobox
                if (_vista is ControlViajes ctrl)
                {
                    var cmbTax = ctrl.Controls.Find("cmbTaxistasForm", true).FirstOrDefault() as System.Windows.Forms.ComboBox;
                    if (cmbTax != null) cmbTax.SelectedValue = viajeCompleto.TaxistaId;

                    var cmbVeh = ctrl.Controls.Find("cmbVehiculosForm", true).FirstOrDefault() as System.Windows.Forms.ComboBox;
                    if (cmbVeh != null) cmbVeh.SelectedValue = viajeCompleto.VehiculoId;

                    var cmbRuta = ctrl.Controls.Find("cmbRutaFinal", true).FirstOrDefault() as System.Windows.Forms.ComboBox;
                    if (cmbRuta != null) cmbRuta.Text = viajeCompleto.RutaDestinoFinal;

                    var txtObs = ctrl.Controls.Find("txtObservacionesGenerales", true).FirstOrDefault() as System.Windows.Forms.TextBox;
                    if (txtObs != null) txtObs.Text = viajeCompleto.ObservacionesGenerales;
                }

                _vista.TarifaValue = viajeCompleto.Tarifa;
                _vista.EstadoSeleccionado = viajeCompleto.Estado;
                _vista.HoraSalidaValue = viajeCompleto.HoraSalida;
                _vista.HoraLlegadaValue = viajeCompleto.HoraLlegada;
                _vista.EsRutaLarga = viajeCompleto.EsRutaLarga;
                _vista.HoraRegresoValue = viajeCompleto.HoraRegreso;
                
                if (_vista is ControlViajes vistaCtrl)
                {
                    vistaCtrl.CargarPasajerosEdicion(viajeCompleto.Pasajeros);
                }

                // Si el viaje no está "Programado", bloqueamos campos para no alterar datos históricos
                if (viajeCompleto.Estado != "Programado" && _vista is ControlViajes ctrlVista)
                {
                    ctrlVista.HabilitarControlesFormulario(false);
                }
                else if (_vista is ControlViajes ctrlV)
                {
                    ctrlV.HabilitarControlesFormulario(true);
                }

                _vista.MostrarFormulario();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar el viaje para edición: {ex.Message}", true);
            }
        }

        private void OnGuardarViaje(object? sender, EventArgs e)
        {
            if (_vista.TaxistaSeleccionadoId <= 0)
            { _vista.MostrarMensaje("Debe seleccionar un taxista.", true); return; }

            if (_vista.VehiculoSeleccionadoId <= 0)
            { _vista.MostrarMensaje("Debe seleccionar un vehículo.", true); return; }

            if (string.IsNullOrWhiteSpace(_vista.RutaDestinoFinalText))
            { _vista.MostrarMensaje("Debe indicar la ruta destino final del viaje.", true); return; }

            if (string.IsNullOrWhiteSpace(_vista.FolioViaje))
            { _vista.MostrarMensaje("El folio del viaje es inválido.", true); return; }

            if (!_vista.ModoEdicion || _vista.EstadoSeleccionado == "Programado")
            {
                var (taxistasRL, vehiculosRL) = _repoViaje.ObtenerIdsRutaLargaHoy();

                if (taxistasRL.Contains(_vista.TaxistaSeleccionadoId) && !_vista.EsRutaLarga)
                {
                    _vista.MostrarMensaje("El chofer ya tiene una ruta larga asignada hoy. Seleccione otro.", true);
                    return;
                }

                if (vehiculosRL.Contains(_vista.VehiculoSeleccionadoId) && !_vista.EsRutaLarga)
                {
                    _vista.MostrarMensaje("La unidad ya tiene una ruta larga asignada hoy. Seleccione otra.", true);
                    return;
                }

                if (_repoViaje.ExisteConflictoHorario(
                    _vista.TaxistaSeleccionadoId, null,
                    _vista.FechaProgramadaValue, _vista.HoraProgramadaValue,
                    _vista.ViajeEditandoId))
                {
                    _vista.MostrarMensaje("El chofer ya tiene un viaje programado en este horario (±30 min). Seleccione otro.", true);
                    return;
                }

                if (_repoViaje.ExisteConflictoHorario(
                    null, _vista.VehiculoSeleccionadoId,
                    _vista.FechaProgramadaValue, _vista.HoraProgramadaValue,
                    _vista.ViajeEditandoId))
                {
                    _vista.MostrarMensaje("La unidad ya tiene un viaje asignado en este horario (±30 min). Seleccione otra.", true);
                    return;
                }
            }

            var pasajeros = _vista.ObtenerPasajeros();

            try
            {
                var viaje = new Viaje
                {
                    Id = _vista.ViajeEditandoId,
                    Folio = _vista.FolioViaje,
                    FechaProgramada = _vista.FechaProgramadaValue,
                    HoraProgramada = _vista.HoraProgramadaValue,
                    TaxistaId = _vista.TaxistaSeleccionadoId,
                    VehiculoId = _vista.VehiculoSeleccionadoId,
                    RutaDestinoFinal = _vista.RutaDestinoFinalText,
                    Tarifa = _vista.TarifaValue,
                    ObservacionesGenerales = _vista.ObservacionesGeneralesText,
                    Estado = _vista.EstadoSeleccionado,
                    HoraSalida = _vista.HoraSalidaValue,
                    HoraLlegada = _vista.HoraLlegadaValue,
                    EsRutaLarga = _vista.EsRutaLarga,
                    HoraRegreso = _vista.HoraRegresoValue
                };

                if (_vista.ModoEdicion)
                {
                    _repoViaje.Modificar(viaje);
                    _repoPasajero.EliminarPorViaje(viaje.Id);
                    foreach (var pasajero in pasajeros)
                    {
                        pasajero.ViajeId = viaje.Id;
                        _repoPasajero.Insertar(pasajero);
                    }
                    _vista.MostrarMensaje($"✅ Viaje {viaje.Folio} actualizado correctamente.");
                }
                else
                {
                    int nuevoId = _repoViaje.Insertar(viaje);
                    foreach (var pasajero in pasajeros)
                    {
                        pasajero.ViajeId = nuevoId;
                        _repoPasajero.Insertar(pasajero);
                    }
                    _vista.MostrarMensaje($"✅ Viaje {viaje.Folio} registrado con {pasajeros.Count} pasajero(s).");
                }

                _vista.OcultarFormulario();
                CargarListaViajes();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar viaje: {ex.Message}", true);
            }
        }

        private void OnEliminarViaje(object? sender, EventArgs e)
        {
            var viaje = _vista.ObtenerViajeSeleccionado();
            if (viaje == null)
            { _vista.MostrarMensaje("Seleccione un viaje de la lista para eliminar.", true); return; }

            if (viaje.Estado == "En Curso")
            { _vista.MostrarMensaje("No puede eliminar un viaje que está en curso. Cáncelo primero.", true); return; }

            var confirmacion = System.Windows.Forms.MessageBox.Show(
                $"¿Está seguro de eliminar el viaje '{viaje.Folio}'?",
                "Confirmar eliminación",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning);

            if (confirmacion != System.Windows.Forms.DialogResult.Yes) return;

            try
            {
                _repoPasajero.EliminarPorViaje(viaje.Id);
                _repoViaje.Eliminar(viaje.Id);
                _vista.MostrarMensaje($"Viaje {viaje.Folio} eliminado correctamente.");
                CargarListaViajes();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al eliminar viaje: {ex.Message}", true);
            }
        }
    }
}
