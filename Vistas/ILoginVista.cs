using System;

namespace TaxisSMG.Vistas
{
    public interface ILoginVista
    {
        string UsuarioText { get; }
        string ContrasenaText { get; }

        event EventHandler AlIntentarIniciarSesion;
        event EventHandler AlRecuperarContrasena;

        void MostrarMensaje(string mensaje, bool esError = true);
        void LimpiarCampos();
    }
}
