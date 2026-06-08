using System;
using System.Windows.Forms;

namespace TaxisSMG.Vistas
{
    public interface IFormPrincipalVista
    {
        void CargarVista(UserControl vistaControl);
        void MostrarDashboard(UserControl dashboardView);
        void ActualizarTituloModulo(string titulo);
        void MostrarMensaje(string mensaje, string titulo = "Información", bool esError = false);

        string NombreUsuarioActivo { set; }
        string RolUsuarioActivo { set; }

        void ConfigurarMenuPorRol(string rol);

        event EventHandler? AlSeleccionarInicio;
        event EventHandler? AlSeleccionarPasajero;

        event EventHandler? AlSeleccionarTaxisChoferes;
        event EventHandler? AlSeleccionarPaqueteria;
        event EventHandler? AlSeleccionarHistorial;
        event EventHandler? AlSeleccionarTaxistas;
        event EventHandler? AlSeleccionarReportes;
        event EventHandler? AlSeleccionarConfiguracion;
        event EventHandler? AlSeleccionarUsuarios;
        event EventHandler? AlSeleccionarCierreTurno;
        event EventHandler? AlCerrarSesion;

        event EventHandler? AlSeleccionarAdminChoferes;
        event EventHandler? AlSeleccionarAdminUnidades;
        event EventHandler? AlSeleccionarAdminUsuarios;
        event EventHandler? AlSeleccionarAdminReportes;

        event EventHandler? AlSeleccionarGestionViajes;
    }
}
