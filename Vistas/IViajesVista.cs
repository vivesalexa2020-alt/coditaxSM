using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IViajesVista
    {
        // Propiedades del filtro y formulario
        string FiltroActual { get; }
        string FolioViaje { get; set; }
        DateTime FechaProgramadaValue { get; set; }
        TimeSpan HoraProgramadaValue { get; set; }
        int TaxistaSeleccionadoId { get; }
        int VehiculoSeleccionadoId { get; }
        string RutaDestinoFinalText { get; }
        decimal TarifaValue { get; set; }
        string ObservacionesGeneralesText { get; }
        string EstadoSeleccionado { get; set; }
        TimeSpan? HoraSalidaValue { get; set; }
        TimeSpan? HoraLlegadaValue { get; set; }
        bool EsRutaLarga { get; set; }
        TimeSpan? HoraRegresoValue { get; set; }

        int ViajeEditandoId { get; set; }
        bool ModoEdicion { get; set; }

        // Eventos
        event EventHandler AlNuevoViaje;
        event EventHandler AlGuardarViaje;
        event EventHandler AlCancelarFormulario;
        event EventHandler AlFiltrar;
        event EventHandler AlAgregarPasajero;
        event EventHandler AlQuitarPasajero;
        event EventHandler AlEditarViaje;
        event EventHandler AlEliminarViaje;
        event EventHandler AlTaxistaCambiado;

        // Métodos de vista
        void CargarListaViajes(List<Viaje> viajes);
        void CargarSelectores(List<Taxista> taxistas, List<Vehiculo> vehiculos, List<RutaPrecio> rutas);
        void FiltrarVehiculos(List<Vehiculo> vehiculos);
        void MostrarFormulario();
        void OcultarFormulario();
        void LimpiarFormulario();
        void MostrarMensaje(string mensaje, bool esError = false);
        void AgregarFilaPasajero();
        void QuitarFilaPasajeroSeleccionada();
        List<PasajeroViaje> ObtenerPasajeros();
        Viaje? ObtenerViajeSeleccionado();
        void ConfigurarModoSimplificado(bool simplificado);
    }
}
