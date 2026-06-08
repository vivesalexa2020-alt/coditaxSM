using System;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;
using System.Windows.Forms;

namespace TaxisSMG.Presentadores
{
    public class PresentadorUsuarios
    {
        private readonly ControlUsuarios _vista;
        private readonly RepositorioUsuario _repositorio;

        public event EventHandler<Usuario>? AlGuardarUsuario;

        public PresentadorUsuarios(ControlUsuarios vista, RepositorioUsuario repositorio)
        {
            _vista = vista;
            _repositorio = repositorio;

            _vista.Load += (s, e) =>
            {
                _vista.AlGuardar += OnGuardar;
                _vista.AlNuevo += OnNuevo;
                _vista.AlEliminarSeleccionado += OnEliminarSeleccionado;
                _vista.AlCancelarEdicion += OnCancelarEdicion;
            };
        }

        public void Iniciar()
        {
            _vista.LimpiarCampos();
            CargarListado();
        }

        private void CargarListado()
        {
            try
            {
                var usuarios = _repositorio.ObtenerTodos();
                _vista.CargarUsuarios(usuarios);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al cargar la lista de usuarios: {ex.Message}", true);
            }
        }

        private void OnNuevo(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }

        private void OnGuardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_vista.UsuarioText) ||
                string.IsNullOrWhiteSpace(_vista.ContrasenaText) ||
                string.IsNullOrWhiteSpace(_vista.NombreCompletoText) ||
                string.IsNullOrWhiteSpace(_vista.RolSeleccionado) ||
                string.IsNullOrWhiteSpace(_vista.EstadoValue))
            {
                _vista.MostrarMensaje("Debe completar todos los campos del formulario.", true);
                return;
            }

            try
            {
                if (_vista.EsModoEdicion)
                {
                    var existente = _repositorio.ObtenerPorUsuario(_vista.UsuarioText.ToLower());
                    if (existente != null && existente.Id != _vista.IdSeleccionado)
                    {
                        _vista.MostrarMensaje($"El nombre de usuario '{_vista.UsuarioText}' ya está registrado por otro usuario.", true);
                        return;
                    }

                    var usuario = new Usuario
                    {
                        Id = _vista.IdSeleccionado,
                        NombreUsuario = _vista.UsuarioText.ToLower(),
                        ContrasenaHash = Encriptador.CalcularSHA256(_vista.ContrasenaText),
                        NombreCompleto = _vista.NombreCompletoText,
                        Rol = _vista.RolSeleccionado,
                        Estado = _vista.EstadoValue
                    };

                    _repositorio.Modificar(usuario);
                    _vista.MostrarMensaje("Usuario actualizado correctamente.");
                    AlGuardarUsuario?.Invoke(this, usuario);
                }
                else
                {
                    var usuarioExistente = _repositorio.ObtenerPorUsuario(_vista.UsuarioText.ToLower());
                    if (usuarioExistente != null)
                    {
                        _vista.MostrarMensaje($"El nombre de usuario '{_vista.UsuarioText}' ya está registrado.", true);
                        return;
                    }

                    var usuario = new Usuario
                    {
                        NombreUsuario = _vista.UsuarioText.ToLower(),
                        ContrasenaHash = Encriptador.CalcularSHA256(_vista.ContrasenaText),
                        NombreCompleto = _vista.NombreCompletoText,
                        Rol = _vista.RolSeleccionado,
                        Estado = _vista.EstadoValue
                    };

                    _repositorio.Insertar(usuario);
                    _vista.MostrarMensaje("Usuario registrado correctamente.");
                }

                _vista.LimpiarCampos();
                CargarListado();
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al guardar usuario: {ex.Message}", true);
            }
        }

        private void OnEliminarSeleccionado(object? sender, EventArgs e)
        {
            var usuario = _vista.ObtenerSeleccionado();
            if (usuario == null)
            {
                _vista.MostrarMensaje("Por favor, seleccione un usuario de la lista para eliminar.", true);
                return;
            }

            if (usuario.NombreUsuario.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                _vista.MostrarMensaje("Por razones de seguridad, el administrador por defecto ('admin') no puede ser eliminado del sistema.", true);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el acceso al usuario '{usuario.NombreUsuario}' ({usuario.NombreCompleto})?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _repositorio.Eliminar(usuario.Id);
                    _vista.MostrarMensaje("Usuario eliminado correctamente.");
                    _vista.LimpiarCampos();
                    CargarListado();
                }
                catch (Exception ex)
                {
                    _vista.MostrarMensaje($"Error al eliminar usuario: {ex.Message}", true);
                }
            }
        }

        private void OnCancelarEdicion(object? sender, EventArgs e)
        {
            _vista.LimpiarCampos();
        }
    }
}
