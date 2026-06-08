using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface ITaxistasVista
    {
        int IdSeleccionado { get; set; }
        string NombreText { get; set; }
        string ApellidosText { get; set; }
        string LicenciaText { get; set; }
        string TelefonoText { get; set; }
        string DireccionText { get; set; }
        string RFCText { get; set; }
        string NumeroEmergenciaText { get; set; }
        DateTime? FechaNacimientoValue { get; set; }
        DateTime? FechaVencimientoLicenciaValue { get; set; }
        bool ActivoValue { get; set; }
        string? RutaFoto { get; set; }
        bool EsModoEdicion { get; set; }

        event EventHandler AlGuardar;
        event EventHandler AlNuevo;
        event EventHandler AlDarDeBaja;
        event EventHandler AlCancelarEdicion;
        event EventHandler AlActualizar;

        void CargarTaxistas(List<Taxista> taxistas);
        void MostrarMensaje(string mensaje, bool esError = false);
        void LimpiarCampos();
        Taxista? ObtenerSeleccionado();
        void ModoSoloConsulta();
    }
}
