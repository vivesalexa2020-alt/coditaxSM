using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IPaqueteriaVista
    {
        int IdSeleccionado { get; set; }
        string RemitenteText { get; set; }
        string DestinatarioText { get; set; }
        string TelefonoText { get; set; }
        string DireccionOrigenText { get; set; }
        string DireccionDestinoText { get; set; }
        string DescripcionText { get; set; }
        decimal PesoValue { get; set; }
        decimal PrecioValue { get; set; }
        DateTime FechaValue { get; set; }
        string EstadoSeleccionado { get; set; }
        int TaxistaSeleccionadoId { get; }
        int VehiculoSeleccionadoId { get; }
        bool EsModoEdicion { get; set; }
        string TextoBusqueda { get; }

        event EventHandler? AlGuardar;
        event EventHandler? AlModificarSeleccionado;
        event EventHandler? AlEliminarSeleccionado;
        event EventHandler? AlCancelarEdicion;
        event EventHandler? AlBuscar;

        void CargarPaquetes(List<Paquete> paquetes);
        void CargarSelectores(List<Taxista> taxistas, List<Vehiculo> vehiculos);
        void MostrarMensaje(string mensaje, bool esError = false);
        void LimpiarCampos();
        Paquete? ObtenerSeleccionado();
    }
}
