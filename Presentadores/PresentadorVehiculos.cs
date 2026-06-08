using System;
using System.Linq;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorVehiculos
    {
        private readonly ControlVehiculos _vista;
        private readonly RepositorioVehiculo _repositorio;
        private readonly RepositorioTaxista _repositorioTaxista;

        public PresentadorVehiculos(ControlVehiculos vista, RepositorioVehiculo repositorio, RepositorioTaxista repositorioTaxista)
        {
            _vista = vista;
            _repositorio = repositorio;
            _repositorioTaxista = repositorioTaxista;

            _vista.Load += (s, e) =>
            {
                _vista.AlGuardar += OnGuardar;
                _vista.AlNuevo += OnNuevo;
                _vista.AlCancelarEdicion += OnCancelarEdicion;
            };
        }

        public void Iniciar()
        {
            CargarConductores();
            CargarListado();
        }

        private void CargarConductores()
        {
            try
            {
                var conductores = _repositorioTaxista.ObtenerTodos()
                    .OrderBy(t => t.NombreCompleto).ToList();
                _vista.CargarConductores(conductores);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar conductores: {ex.Message}", true);
            }
        }

        private void CargarListado()
        {
            try
            {
                var vehiculos = _repositorio.ObtenerTodos();
                _vista.CargarVehiculos(vehiculos);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar unidades: {ex.Message}", true);
            }
        }

        private void OnNuevo(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.NumeroEconomicoText) ||
                string.IsNullOrWhiteSpace(_vista.PlacaText) ||
                string.IsNullOrWhiteSpace(_vista.MarcaText) ||
                string.IsNullOrWhiteSpace(_vista.ModeloText))
            {
                _vista.MostrarMensaje("Debe completar los campos obligatorios (Nº Económico, Placas, Marca, Modelo).", true);
                return;
            }

            string placa = _vista.PlacaText.ToUpper();
            if (_repositorio.PlacaExiste(placa, _vista.EsModoEdicion ? _vista.IdSeleccionado : null))
            {
                _vista.MostrarMensaje("Ya existe otra unidad registrada con esa placa.", true);
                return;
            }

            try
            {
                var vehiculo = new Vehiculo
                {
                    Id = _vista.IdSeleccionado,
                    NumeroEconomico = _vista.NumeroEconomicoText,
                    Placa = placa,
                    Marca = _vista.MarcaText,
                    Modelo = _vista.ModeloText,
                    Anio = _vista.AnioValue,
                    NumeroSerie = _vista.NumeroSerieText,
                    Color = _vista.ColorText,
                    Propietario = _vista.PropietarioText,
                    ConductorAsignado = _vista.ConductorAsignadoText,
                    Estado = _vista.EstadoValue
                };

                if (_vista.EsModoEdicion)
                {
                    _repositorio.Modificar(vehiculo);
                    _vista.MostrarMensaje("Unidad actualizada correctamente.");
                }
                else
                {
                    _repositorio.Insertar(vehiculo);
                    _vista.MostrarMensaje("Unidad registrada correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar unidad: {ex.Message}", true);
            }
        }

        private void OnCancelarEdicion(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }
    }
}
