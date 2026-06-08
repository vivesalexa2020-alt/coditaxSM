using System;
using System.Linq;
using System.Windows.Forms;
using TaxisSMG.Datos;
using TaxisSMG.Modelos;
using TaxisSMG.Vistas;

namespace TaxisSMG.Presentadores
{
    public class PresentadorHistorial
    {
        private readonly IHistorialVista _vista;
        private readonly RepositorioViaje _repositorio;

        public PresentadorHistorial(IHistorialVista vista)
        {
            _vista = vista;
            _repositorio = new RepositorioViaje();

            _vista.AlCargar += OnCargar;
            _vista.AlBuscar += OnBuscar;
            _vista.AlVerDetalle += OnVerDetalle;
        }

        public void Iniciar()
        {
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            try
            {
                var viajes = _repositorio.ObtenerPorFiltro("todos");
                _vista.CargarViajes(viajes);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar historial: {ex.Message}", true);
            }
        }

        private void OnCargar(object? sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void OnBuscar(object? sender, EventArgs e)
        {
            try
            {
                string? filtro = _vista.TextoBusqueda;
                string estado = _vista.FiltroEstado;
                DateTime desde = _vista.FechaDesde;
                DateTime hasta = _vista.FechaHasta;

                var viajes = _repositorio.Filtrar(filtro, estado, desde, hasta);
                _vista.CargarViajes(viajes);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al buscar: {ex.Message}", true);
            }
        }

        private void OnVerDetalle(object? sender, EventArgs e)
        {
            try
            {
                var viaje = _vista.ObtenerSeleccionado();
                if (viaje == null)
                {
                    _vista.MostrarMensaje("Seleccione un viaje para ver el detalle.");
                    return;
                }

                var viajeCompleto = _repositorio.ObtenerPorId(viaje.Id);
                if (viajeCompleto == null) return;

                string detalle = $"Folio: {viajeCompleto.Folio}\n" +
                                 $"Fecha: {viajeCompleto.FechaProgramada:dd/MM/yyyy}\n" +
                                 $"Hora: {viajeCompleto.HoraProgramada:hh\\:mm}\n" +
                                 $"Taxista: {viajeCompleto.NombreTaxista}\n" +
                                 $"Vehículo: {viajeCompleto.PlacaVehiculo}\n" +
                                 $"Ruta: {viajeCompleto.RutaDestinoFinal}\n" +
                                 $"Tarifa: ${viajeCompleto.Tarifa:N2}\n" +
                                 $"Estado: {viajeCompleto.Estado}\n" +
                                 $"Ingresos totales: ${viajeCompleto.TotalIngresos:N2}\n" +
                                 $"Operador: {viajeCompleto.NombreOperador}\n" +
                                 $"Observaciones: {viajeCompleto.ObservacionesGenerales}\n" +
                                 "\n--- PASAJEROS ---\n";

                if (viajeCompleto.Pasajeros.Count == 0)
                {
                    detalle += "(Sin pasajeros registrados)";
                }
                else
                {
                    for (int i = 0; i < viajeCompleto.Pasajeros.Count; i++)
                    {
                        var p = viajeCompleto.Pasajeros[i];
                        detalle += $"\n{i + 1}. {p.NombrePasajero} {(p.EsMenor ? "(Menor)" : "")}\n" +
                                   $"   Destino: {p.RutaDestino}\n" +
                                   $"   Precio: ${p.Precio:N2}\n" +
                                   $"   Obs: {p.Observacion}";
                    }
                }

                MessageBox.Show(detalle, $"Detalle del Viaje - {viajeCompleto.Folio}",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al mostrar detalle: {ex.Message}", true);
            }
        }
    }
}
