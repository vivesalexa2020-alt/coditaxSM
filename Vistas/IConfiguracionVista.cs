using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IConfiguracionVista
    {
        int IdSeleccionado { get; set; }
        string OrigenText { get; set; }
        string DestinoText { get; set; }
        decimal PrecioValue { get; set; }
        string EstadoSeleccionado { get; set; }
        bool EsModoEdicion { get; set; }
        string TextoBusqueda { get; }

        event EventHandler AlGuardar;
        event EventHandler AlNuevo;
        event EventHandler AlModificarSeleccionado;
        event EventHandler AlEliminarSeleccionado;
        event EventHandler AlCancelarEdicion;
        event EventHandler AlBuscar;

        void CargarRutas(List<RutaPrecio> rutas);
        void MostrarMensaje(string mensaje, bool esError = false);
        void LimpiarCampos();
        RutaPrecio? ObtenerSeleccionado();
    }
}
