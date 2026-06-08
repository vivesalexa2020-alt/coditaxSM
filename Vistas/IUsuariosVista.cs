using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IUsuariosVista
    {
        int IdSeleccionado { get; set; }
        bool EsModoEdicion { get; set; }
        string UsuarioText { get; set; }
        string ContrasenaText { get; set; }
        string NombreCompletoText { get; set; }
        string RolSeleccionado { get; set; }
        string EstadoValue { get; set; }

        event EventHandler? AlNuevo;
        event EventHandler? AlGuardar;
        event EventHandler? AlEliminarSeleccionado;
        event EventHandler? AlCancelarEdicion;

        void CargarUsuarios(List<Usuario> usuarios);
        void MostrarMensaje(string mensaje, bool esError = false);
        void LimpiarCampos();
        Usuario? ObtenerSeleccionado();
    }
}
