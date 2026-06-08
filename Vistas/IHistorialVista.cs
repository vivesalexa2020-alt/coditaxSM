using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IHistorialVista
    {
        string TextoBusqueda { get; }
        DateTime FechaDesde { get; set; }
        DateTime FechaHasta { get; set; }
        string FiltroEstado { get; }
        void CargarViajes(List<Viaje> viajes);
        Viaje? ObtenerSeleccionado();
        void MostrarMensaje(string mensaje, bool esError = false);

        event EventHandler? AlCargar;
        event EventHandler? AlBuscar;
        event EventHandler? AlVerDetalle;
    }
}
