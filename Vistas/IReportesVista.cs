using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface IReportesVista
    {
        DateTime FechaInicioValue { get; set; }
        DateTime FechaFinValue { get; set; }
        int? TaxistaSeleccionadoId { get; }
        int? OperadorSeleccionadoId { get; }

        int TotalViajes { set; }
        decimal MontoTotal { set; }
        int Cancelaciones { set; }
        decimal Comisiones { set; }

        event EventHandler? AlBuscarReportes;
        event EventHandler? AlLimpiarFiltros;
        event EventHandler? AlGenerarPDF;

        void CargarViajes(List<Viaje> viajes);
        void CargarFiltros(List<Taxista> taxistas, List<Usuario> operadores);
        void MostrarMensaje(string mensaje, bool esError = false);
        List<Viaje> ViajesActuales { get; }
    }
}
