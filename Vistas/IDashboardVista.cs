using System;
using System.Collections.Generic;

namespace TaxisSMG.Vistas
{
    public interface IDashboardVista
    {
        void MostrarIngresosHoy(decimal ingresos);
        void MostrarViajesCompletadosHoy(int cantidad);
        void MostrarChoferesActivos(int cantidad);
        void MostrarViajesProgramadosHoy(int cantidad);
        void MostrarViajesEnCurso(int cantidad);
        void ConfigurarModo(string rol);
        void MostrarGraficaSemanal(int[] viajesPorDia, string[] etiquetas);
        void MostrarAlertas(List<(string mensaje, bool esAdvertencia)> alertas);
        void MostrarMensaje(string mensaje, bool esError = false);
        void MostrarEstadoTurno(string texto, bool turnoActivo);
        event EventHandler? AlIniciarTurno;
    }
}
