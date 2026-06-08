using System;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;
using System.Windows.Forms;

namespace TaxisSMG.Presentadores
{
    public class PresentadorTaxistas
    {
        private readonly ControlTaxistas _vista;
        private readonly RepositorioTaxista _repositorio;

        public PresentadorTaxistas(ControlTaxistas vista, RepositorioTaxista repositorio)
        {
            _vista = vista;
            _repositorio = repositorio;

            _vista.Load += (s, e) =>
            {
                _vista.AlGuardar += OnGuardar;
                _vista.AlNuevo += OnNuevo;
                _vista.AlDarDeBaja += OnDarDeBaja;
                _vista.AlCancelarEdicion += OnCancelarEdicion;
                _vista.AlActualizar += (s, ev) => CargarListado();
            };
        }

        public void Iniciar()
        {
            CargarListado();
        }

        private void CargarListado()
        {
            try
            {
                var taxistas = _repositorio.ObtenerTodos();
                _vista.CargarTaxistas(taxistas);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar conductores: {ex.Message}", true);
            }
        }

        private void OnNuevo(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.NombreText) ||
                string.IsNullOrWhiteSpace(_vista.ApellidosText) ||
                string.IsNullOrWhiteSpace(_vista.LicenciaText) ||
                string.IsNullOrWhiteSpace(_vista.TelefonoText))
            {
                _vista.MostrarMensaje("Debe completar los campos obligatorios (Nombre, Apellidos, Licencia, Teléfono).", true);
                return;
            }

            if (_vista.TelefonoText.Length != 10)
            {
                _vista.MostrarMensaje("El teléfono debe tener exactamente 10 dígitos.", true);
                return;
            }

            string licencia = _vista.LicenciaText.ToUpper();
            if (_repositorio.LicenciaExiste(licencia, _vista.EsModoEdicion ? _vista.IdSeleccionado : null))
            {
                _vista.MostrarMensaje("Ya existe un chofer registrado con ese número de licencia.", true);
                return;
            }

            try
            {
                var taxista = new Taxista
                {
                    Id = _vista.IdSeleccionado,
                    Nombre = _vista.NombreText,
                    Apellidos = _vista.ApellidosText,
                    Licencia = licencia,
                    Telefono = _vista.TelefonoText,
                    Direccion = string.IsNullOrWhiteSpace(_vista.DireccionText) ? null : _vista.DireccionText,
                    RFC = string.IsNullOrWhiteSpace(_vista.RFCText) ? null : _vista.RFCText,
                    FechaNacimiento = _vista.FechaNacimientoValue,
                    FechaVencimientoLicencia = _vista.FechaVencimientoLicenciaValue,
                    NumeroEmergencia = string.IsNullOrWhiteSpace(_vista.NumeroEmergenciaText) ? null : _vista.NumeroEmergenciaText,
                    Activo = _vista.ActivoValue,
                    Foto = _vista.RutaFoto
                };

                if (_vista.EsModoEdicion)
                {
                    _repositorio.Modificar(taxista);
                    _vista.MostrarMensaje("Datos del chofer actualizados correctamente.");
                }
                else
                {
                    _repositorio.Insertar(taxista);
                    _vista.MostrarMensaje("Chofer registrado correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar chofer: {ex.Message}", true);
            }
        }

        private void OnDarDeBaja(object? sender, EventArgs e)
        {
            var taxista = _vista.ObtenerSeleccionado();
            if (taxista == null)
            {
                _vista.MostrarMensaje("Seleccione un chofer de la lista para dar de baja.", true);
                return;
            }

            string accion = taxista.Activo ? "dar de baja (marcar como inactivo)" : "dar de alta (marcar como activo)";
            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea {accion} al chofer '{taxista.NombreCompleto}'?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    taxista.Activo = !taxista.Activo;
                    _repositorio.Modificar(taxista);
                    _vista.MostrarMensaje(taxista.Activo
                        ? "Chofer dado de alta correctamente."
                        : "Chofer dado de baja correctamente.");
                    _vista.LimpiarCampos();
                    CargarListado();
                }
                catch (Exception ex)
                {
                    _vista.MostrarMensaje($"Error al cambiar estado: {ex.Message}", true);
                }
            }
        }

        private void OnCancelarEdicion(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }
    }
}
