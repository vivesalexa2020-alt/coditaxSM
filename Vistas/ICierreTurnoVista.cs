using System;
using System.Collections.Generic;
using TaxisSMG.Modelos;

namespace TaxisSMG.Vistas
{
    public interface ICierreTurnoVista
    {
        void MostrarResumen(int viajesAsignados, int viajesCompletados, int viajesCancelados,
                            int viajesPendientes, int totalPasajeros, decimal totalIngresos,
                            int paquetesRegistrados, int paquetesEntregados,
                            string fechaTurno);
        void CargarViajesTurno(List<Viaje> viajes);
        void MostrarMensaje(string mensaje, bool esError = false);

        void MostrarInfoTurno(string operador, DateTime inicio, DateTime? fin, bool activo, double horasTrabajadas);

        void MostrarPanelOperador(bool visible);
        void MostrarPanelAdmin(bool visible);

        void CargarHistorialTurnos(List<Turno> turnos);
        void CargarSelectorOperadores(List<Usuario> operadores);
        int? OperadorFiltroHistorial { get; }
        DateTime FechaDesdeHistorial { get; }
        DateTime FechaHastaHistorial { get; }

        event EventHandler? AlCerrarTurno;
        event EventHandler? AlActualizar;
        event EventHandler? AlFiltrarHistorial;
        event EventHandler? AlExportarHistorial;
    }
}
