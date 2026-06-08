using System;
using System.Windows.Forms;
using TaxisSMG.Datos;
using TaxisSMG.Modelos;
using TaxisSMG.Vistas;

namespace TaxisSMG.Presentadores
{
    public class PresentadorPasajeros
    {
        private readonly ControlPasajeros _vista;
        private readonly RepositorioPasajero _repositorio;

        public PresentadorPasajeros(ControlPasajeros vista, RepositorioPasajero repositorio)
        {
            _vista = vista;
            _repositorio = repositorio;

            _vista.AlNuevo += (s, e) => _vista.LimpiarCampos();
            _vista.AlGuardar += OnGuardar;
            _vista.AlModificarSeleccionado += OnModificarSeleccionado;
            _vista.AlEliminarSeleccionado += OnEliminarSeleccionado;
            _vista.AlCancelarEdicion += (s, e) => _vista.LimpiarCampos();
        }

        public void Iniciar()
        {
            CargarListado();
        }

        private void CargarListado()
        {
            try
            {
                _vista.CargarPasajeros(_repositorio.ObtenerTodos());
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar pasajeros: {ex.Message}", true);
            }
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.NombreText) ||
                string.IsNullOrWhiteSpace(_vista.ApellidosText) ||
                string.IsNullOrWhiteSpace(_vista.TelefonoText) ||
                string.IsNullOrWhiteSpace(_vista.GeneroSeleccionado))
            {
                _vista.MostrarMensaje("Debe completar nombre, apellidos, telefono y genero.", true);
                return;
            }

            try
            {
                var pasajero = new Pasajero
                {
                    Id = _vista.IdSeleccionado,
                    Nombre = _vista.NombreText,
                    Apellidos = _vista.ApellidosText,
                    Telefono = _vista.TelefonoText,
                    Edad = _vista.EdadValue,
                    Genero = _vista.GeneroSeleccionado,
                    Destino = string.IsNullOrWhiteSpace(_vista.DestinoText) ? null : _vista.DestinoText,
                    Tipo = string.IsNullOrWhiteSpace(_vista.TipoSeleccionado) ? null : _vista.TipoSeleccionado,
                    DireccionOrigen = string.IsNullOrWhiteSpace(_vista.DireccionOrigenText) ? null : _vista.DireccionOrigenText,
                    HoraSolicitud = _vista.HoraSolicitudValue,
                    PuntoRecogida = string.IsNullOrWhiteSpace(_vista.PuntoRecogidaText) ? null : _vista.PuntoRecogidaText,
                    HoraReservada = _vista.HoraReservadaValue,
                    LugaresReservados = _vista.LugaresReservadosValue,
                    TiempoLlegada = _vista.HoraLlegadaValue
                };

                if (_vista.EsModoEdicion)
                {
                    if (pasajero.TiempoLlegada == null)
                        pasajero.TiempoLlegada = DateTime.Now.TimeOfDay;
                    _repositorio.Modificar(pasajero);
                    _vista.MostrarMensaje("Pasajero actualizado correctamente.");
                }
                else
                {
                    pasajero.TiempoLlegada = DateTime.Now.TimeOfDay;
                    if (pasajero.HoraSolicitud == null)
                        pasajero.HoraSolicitud = DateTime.Now.TimeOfDay;
                    _repositorio.Insertar(pasajero);
                    _vista.MostrarMensaje("Pasajero registrado correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar pasajero: {ex.Message}", true);
            }
        }

        private void OnModificarSeleccionado(object? sender, EventArgs e)
        {
            var pasajero = _vista.ObtenerSeleccionado();
            if (pasajero == null)
            {
                _vista.MostrarMensaje("Seleccione un pasajero de la lista para modificar.", true);
                return;
            }

            _vista.IdSeleccionado = pasajero.Id;
            _vista.NombreText = pasajero.Nombre;
            _vista.ApellidosText = pasajero.Apellidos;
            _vista.TelefonoText = pasajero.Telefono;
            _vista.EdadValue = pasajero.Edad;
            _vista.GeneroSeleccionado = pasajero.Genero;
            _vista.DestinoText = pasajero.Destino ?? "";
            _vista.TipoSeleccionado = pasajero.Tipo ?? "";
            _vista.DireccionOrigenText = pasajero.DireccionOrigen ?? "";
            _vista.HoraSolicitudValue = pasajero.HoraSolicitud;
            _vista.HoraLlegadaValue = pasajero.TiempoLlegada;
            _vista.PuntoRecogidaText = pasajero.PuntoRecogida ?? "";
            _vista.HoraReservadaValue = pasajero.HoraReservada;
            _vista.LugaresReservadosValue = pasajero.LugaresReservados;
            _vista.EsModoEdicion = true;
        }

        private void OnEliminarSeleccionado(object? sender, EventArgs e)
        {
            var pasajero = _vista.ObtenerSeleccionado();
            if (pasajero == null)
            {
                _vista.MostrarMensaje("Seleccione un pasajero de la lista para eliminar.", true);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"Esta seguro de eliminar al pasajero '{pasajero.NombreCompleto}'?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                _repositorio.Eliminar(pasajero.Id);
                _vista.MostrarMensaje("Pasajero eliminado correctamente.");
                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al eliminar pasajero: {ex.Message}", true);
            }
        }

    }
}
