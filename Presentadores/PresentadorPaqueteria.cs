using System;
using System.Windows.Forms;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorPaqueteria
    {
        private readonly ControlPaqueteria _vista;
        private readonly RepositorioPaqueteria _repositorio;
        private readonly RepositorioTaxista _repoTaxista;
        private readonly RepositorioVehiculo _repoVehiculo;

        public PresentadorPaqueteria(ControlPaqueteria vista, RepositorioPaqueteria repositorio,
            RepositorioTaxista repoTaxista, RepositorioVehiculo repoVehiculo)
        {
            _vista = vista;
            _repositorio = repositorio;
            _repoTaxista = repoTaxista;
            _repoVehiculo = repoVehiculo;

            _vista.AlGuardar += OnGuardar;
            _vista.AlModificarSeleccionado += OnModificarSeleccionado;
            _vista.AlEliminarSeleccionado += OnEliminarSeleccionado;
            _vista.AlCancelarEdicion += (s, e) => _vista.LimpiarCampos();
            _vista.AlBuscar += OnBuscar;
        }

        public void Iniciar()
        {
            CargarSelectores();
            CargarListado();
        }

        private void CargarSelectores()
        {
            try
            {
                var taxistas = _repoTaxista.ObtenerTodos(soloActivos: true);
                var vehiculos = _repoVehiculo.ObtenerTodos(soloActivos: true);
                _vista.CargarSelectores(taxistas, vehiculos);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar catálogos: {ex.Message}", true);
            }
        }

        private void CargarListado(string? filtro = null)
        {
            try
            {
                var paquetes = string.IsNullOrWhiteSpace(filtro)
                    ? _repositorio.ObtenerTodos()
                    : _repositorio.Buscar(filtro);
                _vista.CargarPaquetes(paquetes);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar paquetes: {ex.Message}", true);
            }
        }

        private void OnBuscar(object? sender, EventArgs e)
        {
            CargarListado(_vista.TextoBusqueda);
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.RemitenteText))
            {
                _vista.MostrarMensaje("Debe ingresar el remitente.", true);
                return;
            }
            if (string.IsNullOrWhiteSpace(_vista.DestinatarioText))
            {
                _vista.MostrarMensaje("Debe ingresar el destinatario.", true);
                return;
            }

            try
            {
                var paquete = new Paquete
                {
                    Id = _vista.IdSeleccionado,
                    Remitente = _vista.RemitenteText,
                    Destinatario = _vista.DestinatarioText,
                    TelefonoDestinatario = string.IsNullOrWhiteSpace(_vista.TelefonoText) ? null : _vista.TelefonoText,
                    DireccionOrigen = string.IsNullOrWhiteSpace(_vista.DireccionOrigenText) ? null : _vista.DireccionOrigenText,
                    DireccionDestino = string.IsNullOrWhiteSpace(_vista.DireccionDestinoText) ? null : _vista.DireccionDestinoText,
                    Descripcion = string.IsNullOrWhiteSpace(_vista.DescripcionText) ? null : _vista.DescripcionText,
                    Peso = _vista.PesoValue,
                    Precio = _vista.PrecioValue,
                    FechaEnvio = _vista.FechaValue,
                    Estado = _vista.EstadoSeleccionado,
                    TaxistaId = _vista.TaxistaSeleccionadoId,
                    VehiculoId = _vista.VehiculoSeleccionadoId
                };

                if (_vista.EsModoEdicion)
                {
                    _repositorio.Modificar(paquete);
                    _vista.MostrarMensaje("Paquete actualizado correctamente.");
                }
                else
                {
                    _repositorio.Insertar(paquete);
                    _vista.MostrarMensaje("Paquete registrado correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar paquete: {ex.Message}", true);
            }
        }

        private void OnModificarSeleccionado(object? sender, EventArgs e)
        {
            var paquete = _vista.ObtenerSeleccionado();
            if (paquete == null)
            {
                _vista.MostrarMensaje("Seleccione un paquete de la lista para modificar.", true);
                return;
            }

            _vista.IdSeleccionado = paquete.Id;
            _vista.RemitenteText = paquete.Remitente;
            _vista.DestinatarioText = paquete.Destinatario;
            _vista.TelefonoText = paquete.TelefonoDestinatario ?? "";
            _vista.DireccionOrigenText = paquete.DireccionOrigen ?? "";
            _vista.DireccionDestinoText = paquete.DireccionDestino ?? "";
            _vista.DescripcionText = paquete.Descripcion ?? "";
            _vista.PesoValue = paquete.Peso;
            _vista.PrecioValue = paquete.Precio;
            _vista.FechaValue = paquete.FechaEnvio;
            _vista.EstadoSeleccionado = paquete.Estado;
            if (_vista is ControlPaqueteria ctrl)
            {
                var cmbTax = ctrl.Controls.Find("cmbTaxista", true).FirstOrDefault() as ComboBox;
                if (cmbTax != null) cmbTax.SelectedValue = paquete.TaxistaId;
                var cmbVeh = ctrl.Controls.Find("cmbVehiculo", true).FirstOrDefault() as ComboBox;
                if (cmbVeh != null) cmbVeh.SelectedValue = paquete.VehiculoId;
            }
            _vista.EsModoEdicion = true;
        }

        private void OnEliminarSeleccionado(object? sender, EventArgs e)
        {
            var paquete = _vista.ObtenerSeleccionado();
            if (paquete == null)
            {
                _vista.MostrarMensaje("Seleccione un paquete de la lista para eliminar.", true);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar el paquete de '{paquete.Remitente}' a '{paquete.Destinatario}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _repositorio.Eliminar(paquete.Id);
                    _vista.MostrarMensaje("Paquete eliminado correctamente.");
                    _vista.LimpiarCampos();
                    CargarListado();
                }
                catch (Exception ex)
                {
                    _vista.MostrarMensaje($"Error al eliminar: {ex.Message}", true);
                }
            }
        }
    }
}
