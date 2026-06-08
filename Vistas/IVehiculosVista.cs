using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IVehiculosVista
    {
        int IdSeleccionado { get; set; }
        string NumeroEconomicoText { get; set; }
        string PlacaText { get; set; }
        string MarcaText { get; set; }
        string ModeloText { get; set; }
        int AnioValue { get; set; }
        string NumeroSerieText { get; set; }
        string ColorText { get; set; }
        string PropietarioText { get; set; }
        string ConductorAsignadoText { get; set; }
        string EstadoValue { get; set; }
        bool EsModoEdicion { get; set; }

        event EventHandler AlGuardar;
        event EventHandler AlNuevo;
        event EventHandler AlCancelarEdicion;

        void CargarVehiculos(List<Vehiculo> vehiculos);
        void CargarConductores(List<Taxista> conductores);
        void MostrarMensaje(string mensaje, bool esError = false);
        void LimpiarCampos();
        void ModoSoloConsulta();
    }
}
