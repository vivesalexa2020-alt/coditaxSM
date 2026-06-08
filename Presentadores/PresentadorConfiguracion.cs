using System;
using System.Windows.Forms;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorConfiguracion
    {
        private readonly ControlConfiguracion _vista;
        private readonly RepositorioRuta _repositorio;

        public PresentadorConfiguracion(ControlConfiguracion vista, RepositorioRuta repositorio)
        {
            _vista = vista;
            _repositorio = repositorio;

            _vista.AlGuardar += OnGuardar;
            _vista.AlNuevo += OnNuevo;
            _vista.AlModificarSeleccionado += OnModificarSeleccionado;
            _vista.AlEliminarSeleccionado += OnEliminarSeleccionado;
            _vista.AlCancelarEdicion += (s, e) => _vista.LimpiarCampos();
            _vista.AlBuscar += OnBuscar;
        }

        public void Iniciar()
        {
            CargarListado();
        }

        private void CargarListado(string? filtro = null)
        {
            try
            {
                var rutas = string.IsNullOrWhiteSpace(filtro)
                    ? _repositorio.ObtenerTodos()
                    : _repositorio.Buscar(filtro);
                _vista.CargarRutas(rutas);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar tarifas: {ex.Message}", true);
            }
        }

        private void OnNuevo(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }

        private void OnBuscar(object? sender, EventArgs e)
        {
            CargarListado(_vista.TextoBusqueda);
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.OrigenText))
            {
                _vista.MostrarMensaje("Debe ingresar el origen.", true);
                return;
            }
            if (string.IsNullOrWhiteSpace(_vista.DestinoText))
            {
                _vista.MostrarMensaje("Debe ingresar el destino.", true);
                return;
            }
            if (_vista.PrecioValue < 0)
            {
                _vista.MostrarMensaje("El precio no puede ser negativo.", true);
                return;
            }

            try
            {
                var ruta = new RutaPrecio
                {
                    Id = _vista.IdSeleccionado,
                    Origen = _vista.OrigenText,
                    Destino = _vista.DestinoText,
                    Precio = _vista.PrecioValue,
                    Estado = _vista.EstadoSeleccionado
                };

                if (_vista.EsModoEdicion)
                {
                    _repositorio.Modificar(ruta);
                    _vista.MostrarMensaje("Tarifa actualizada correctamente.");
                }
                else
                {
                    _repositorio.Insertar(ruta);
                    _vista.MostrarMensaje("Tarifa agregada correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar tarifa: {ex.Message}", true);
            }
        }

        private void OnModificarSeleccionado(object? sender, EventArgs e)
        {
            var ruta = _vista.ObtenerSeleccionado();
            if (ruta == null)
            {
                _vista.MostrarMensaje("Seleccione una tarifa de la lista para editar.", true);
                return;
            }

            _vista.IdSeleccionado = ruta.Id;
            _vista.OrigenText = ruta.Origen;
            _vista.DestinoText = ruta.Destino;
            _vista.PrecioValue = ruta.Precio;
            _vista.EstadoSeleccionado = ruta.Estado;
            _vista.EsModoEdicion = true;
        }

        private void OnEliminarSeleccionado(object? sender, EventArgs e)
        {
            var ruta = _vista.ObtenerSeleccionado();
            if (ruta == null)
            {
                _vista.MostrarMensaje("Seleccione una tarifa de la lista para eliminar.", true);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar la tarifa '{ruta.Origen} → {ruta.Destino}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _repositorio.Eliminar(ruta.Id);
                    _vista.MostrarMensaje("Tarifa eliminada correctamente.");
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
