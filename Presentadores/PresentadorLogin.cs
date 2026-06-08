using System;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorLogin
    {
        private readonly ILoginVista _vista;
        private readonly RepositorioUsuario _repositorio;

        // Evento que se dispara al iniciar sesión exitosamente, pasando el objeto Usuario
        public event EventHandler<Usuario>? InicioSesionExitoso;

        public PresentadorLogin(ILoginVista vista, RepositorioUsuario repositorio)
        {
            _vista = vista;
            _repositorio = repositorio;
            _vista.AlIntentarIniciarSesion += OnIntentarIniciarSesion;
            _vista.AlRecuperarContrasena   += OnRecuperarContrasena;
        }

        private void OnRecuperarContrasena(object? sender, EventArgs e)
        {
            using var form = new TaxisSMG.Vistas.FormRecuperarContrasena();
            form.ShowDialog();
        }

        private void OnIntentarIniciarSesion(object? sender, EventArgs e)
        {
            try
            {
                string usuarioInput = _vista.UsuarioText;
                string contrasenaInput = _vista.ContrasenaText;

                // 1. Validar conexión primero (para dar mensajes informativos)
                string errorConexion;
                if (!ConexionBD.ProbarConexion(out errorConexion))
                {
                    _vista.MostrarMensaje($"No se puede conectar a la base de datos. Verifique si PostgreSQL está activo. Detalles: {errorConexion}");
                    return;
                }

                // 2. Buscar usuario en base de datos
                var usuarioBD = _repositorio.ObtenerPorUsuario(usuarioInput);
                if (usuarioBD == null)
                {
                    _vista.MostrarMensaje("El usuario ingresado no existe.");
                    return;
                }

                // 3. Validar que el usuario no esté bloqueado
                if (usuarioBD.Estado == "Bloqueado")
                {
                    _vista.MostrarMensaje("Este usuario ha sido bloqueado. Contacte al administrador.");
                    return;
                }

                // 4. Encriptar contraseña ingresada y comparar con el hash guardado
                string hashInput = Encriptador.CalcularSHA256(contrasenaInput);
                if (usuarioBD.ContrasenaHash.ToLower() != hashInput.ToLower())
                {
                    _vista.MostrarMensaje("La contraseña es incorrecta.");
                    return;
                }

                // 5. Notificar éxito
                InicioSesionExitoso?.Invoke(this, usuarioBD);
            }
            catch (Exception ex)
            {
                _vista.MostrarMensaje($"Error al intentar iniciar sesión: {ex.Message}");
            }
        }
    }
}
