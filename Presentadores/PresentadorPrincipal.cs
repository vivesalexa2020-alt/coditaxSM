using System;
using TaxisSMG.Vistas;
using TaxisSMG.Modelos;
using TaxisSMG.Datos;

namespace TaxisSMG.Presentadores
{
    public class PresentadorPrincipal
    {
        private readonly IFormPrincipalVista _vistaPrincipal;
        private Usuario? _usuarioActual;

        public PresentadorPrincipal(IFormPrincipalVista vistaPrincipal)
        {
            _vistaPrincipal = vistaPrincipal;
        }

        public void Iniciar()
        {
            MostrarLogin();
        }

        public void MostrarLogin()
        {
            var vistaLogin = new ControlLogin();
            var repoUsuario = new RepositorioUsuario();
            var presentadorLogin = new PresentadorLogin(vistaLogin, repoUsuario);

            presentadorLogin.InicioSesionExitoso += (sender, usuarioLogueado) =>
            {
                _usuarioActual = usuarioLogueado;
                MostrarDashboard();
            };

            _vistaPrincipal.CargarVista(vistaLogin);
        }

        public void MostrarLoginDesdeCierre()
        {
            _vistaPrincipal.AlSeleccionarInicio -= OnNavegarInicio;
            _vistaPrincipal.AlSeleccionarPasajero -= OnNavegarPasajeros;

            _vistaPrincipal.AlSeleccionarTaxisChoferes -= OnNavegarTaxisChoferes;
            _vistaPrincipal.AlSeleccionarPaqueteria -= OnNavegarPaqueteria;
            _vistaPrincipal.AlSeleccionarHistorial -= OnNavegarHistorial;
            _vistaPrincipal.AlSeleccionarTaxistas -= OnNavegarTaxistas;
            _vistaPrincipal.AlSeleccionarReportes -= OnNavegarReportes;
            _vistaPrincipal.AlSeleccionarConfiguracion -= OnNavegarConfiguracion;
            _vistaPrincipal.AlSeleccionarUsuarios -= OnNavegarUsuarios;
            _vistaPrincipal.AlSeleccionarCierreTurno -= OnNavegarCierreTurno;
            _vistaPrincipal.AlSeleccionarAdminChoferes -= OnNavegarAdminChoferes;
            _vistaPrincipal.AlSeleccionarAdminUnidades -= OnNavegarAdminUnidades;
            _vistaPrincipal.AlSeleccionarAdminUsuarios -= OnNavegarAdminUsuarios;
            _vistaPrincipal.AlSeleccionarAdminReportes -= OnNavegarAdminReportes;
            _vistaPrincipal.AlSeleccionarGestionViajes -= OnNavegarGestionViajes;
            _vistaPrincipal.AlCerrarSesion -= OnCerrarSesion;
            MostrarLogin();
        }

        private void MostrarDashboard()
        {
            if (_usuarioActual == null) return;

            _vistaPrincipal.NombreUsuarioActivo = _usuarioActual.NombreCompleto;
            _vistaPrincipal.RolUsuarioActivo = _usuarioActual.Rol;

            _vistaPrincipal.ConfigurarMenuPorRol(_usuarioActual.Rol);

            _vistaPrincipal.AlSeleccionarInicio += OnNavegarInicio;
            _vistaPrincipal.AlSeleccionarPasajero += OnNavegarPasajeros;

            _vistaPrincipal.AlSeleccionarTaxisChoferes += OnNavegarTaxisChoferes;
            _vistaPrincipal.AlSeleccionarPaqueteria += OnNavegarPaqueteria;
            _vistaPrincipal.AlSeleccionarHistorial += OnNavegarHistorial;
            _vistaPrincipal.AlSeleccionarTaxistas += OnNavegarTaxistas;
            _vistaPrincipal.AlSeleccionarReportes += OnNavegarReportes;
            _vistaPrincipal.AlSeleccionarConfiguracion += OnNavegarConfiguracion;
            _vistaPrincipal.AlSeleccionarUsuarios += OnNavegarUsuarios;
            _vistaPrincipal.AlSeleccionarCierreTurno += OnNavegarCierreTurno;
            _vistaPrincipal.AlSeleccionarAdminChoferes += OnNavegarAdminChoferes;
            _vistaPrincipal.AlSeleccionarAdminUnidades += OnNavegarAdminUnidades;
            _vistaPrincipal.AlSeleccionarAdminUsuarios += OnNavegarAdminUsuarios;
            _vistaPrincipal.AlSeleccionarAdminReportes += OnNavegarAdminReportes;
            _vistaPrincipal.AlSeleccionarGestionViajes += OnNavegarGestionViajes;
            _vistaPrincipal.AlCerrarSesion += OnCerrarSesion;

            OnNavegarInicio(this, EventArgs.Empty);
        }

        private void CargarDashboard()
        {
            var vista = new ControlDashboard();
            _ = new PresentadorDashboard(vista, _usuarioActual ?? new Usuario { Rol = "Administrador" });
            CargarEnFormulario(vista);
        }

        private void OnNavegarInicio(object? sender, EventArgs e) => CargarDashboard();

        private void OnNavegarPasajeros(object? sender, EventArgs e)
        {
            ActualizarTitulo("REGISTRO DE PASAJEROS");
            var vista = new ControlPasajeros();
            var pres = new PresentadorPasajeros(vista, new RepositorioPasajero());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarTaxistas(object? sender, EventArgs e)
        {
            if (_usuarioActual?.Rol != "Administrador")
            { _vistaPrincipal.MostrarMensaje("Acceso denegado. Solo el Administrador puede registrar taxistas.", "Acceso denegado", true); return; }

            var vista = new ControlTaxistas();
            var pres = new PresentadorTaxistas(vista, new RepositorioTaxista());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarTaxisChoferes(object? sender, EventArgs e)
        {
            ActualizarTitulo("TAXIS / CHOFERES");
            var repo = new RepositorioTaxista();
            var vista = new ControlTaxistas();

            if (_usuarioActual?.Rol != "Administrador")
                vista.ModoSoloConsulta();

            var pres = new PresentadorTaxistas(vista, repo);
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarPaqueteria(object? sender, EventArgs e)
        {
            ActualizarTitulo("PAQUETERÍA");
            var vista = new Vistas.ControlPaqueteria();
            var pres = new PresentadorPaqueteria(vista, new RepositorioPaqueteria(),
                new RepositorioTaxista(), new RepositorioVehiculo());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarHistorial(object? sender, EventArgs e)
        {
            ActualizarTitulo("HISTORIAL");
            var vista = new Vistas.ControlHistorial();
            var pres = new PresentadorHistorial(vista);
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarReportes(object? sender, EventArgs e)
        {
            var vista = new ControlReportes();
            var pres = new PresentadorReportes(vista, new RepositorioViaje(),
                            new RepositorioTaxista(), new RepositorioUsuario());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarConfiguracion(object? sender, EventArgs e)
        {
            ActualizarTitulo("CONFIGURACIÓN");
            var vista = new ControlConfiguracion();
            var pres = new PresentadorConfiguracion(vista, new RepositorioRuta());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarUsuarios(object? sender, EventArgs e)
        {
            if (_usuarioActual?.Rol != "Administrador")
            { _vistaPrincipal.MostrarMensaje("Acceso denegado. Se requiere rol de Administrador.", "Acceso denegado", true); return; }

            var vista = new ControlUsuarios();
            var pres = new PresentadorUsuarios(vista, new RepositorioUsuario());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarCierreTurno(object? sender, EventArgs e)
        {
            if (_usuarioActual == null) return;
            ActualizarTitulo("CIERRE DE TURNO / HISTORIAL");
            var vista = new ControlCierreTurno();
            var pres = new PresentadorCierreTurno(vista, new RepositorioViaje(),
                new RepositorioTurno(), new RepositorioRegistroUnidad(),
                new RepositorioUsuario(), new RepositorioPaqueteria(), _usuarioActual);
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarAdminChoferes(object? sender, EventArgs e)
        {
            ActualizarTitulo("GESTIÓN DE CHOFERES");
            var vista = new ControlTaxistas();
            var pres = new PresentadorTaxistas(vista, new RepositorioTaxista());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarAdminUnidades(object? sender, EventArgs e)
        {
            ActualizarTitulo("GESTIÓN DE UNIDADES");
            var vista = new ControlVehiculos();
            var pres = new PresentadorVehiculos(vista, new RepositorioVehiculo(), new RepositorioTaxista());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarAdminUsuarios(object? sender, EventArgs e)
        {
            ActualizarTitulo("GESTIÓN DE USUARIOS DEL SISTEMA");
            var vista = new ControlUsuarios();
            var pres = new PresentadorUsuarios(vista, new RepositorioUsuario());
            pres.AlGuardarUsuario += (_, usuarioGuardado) =>
            {
                if (_usuarioActual != null && usuarioGuardado.NombreUsuario == _usuarioActual.NombreUsuario)
                {
                    _usuarioActual = usuarioGuardado;
                    _vistaPrincipal.NombreUsuarioActivo = _usuarioActual.NombreCompleto;
                    _vistaPrincipal.RolUsuarioActivo = _usuarioActual.Rol;
                    _vistaPrincipal.ConfigurarMenuPorRol(_usuarioActual.Rol);
                }
            };
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarAdminReportes(object? sender, EventArgs e)
        {
            ActualizarTitulo("REPORTES Y FINANZAS");
            var vista = new ControlReportes();
            var pres = new PresentadorReportes(vista, new RepositorioViaje(),
                            new RepositorioTaxista(), new RepositorioUsuario());
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnNavegarGestionViajes(object? sender, EventArgs e)
        {
            ActualizarTitulo("GESTIÓN DE VIAJES");
            var vista = new ControlViajes();
            vista.ConfigurarModoSimplificado(_usuarioActual?.Rol == "Operador");
            var pres = new PresentadorViajes(
                vista,
                new RepositorioViaje(),
                new RepositorioPasajeroViaje(),
                new RepositorioTaxista(),
                new RepositorioVehiculo(),
                new RepositorioRuta(),
                _usuarioActual?.Rol ?? "Administrador");
            pres.Iniciar();
            CargarEnFormulario(vista);
        }

        private void OnCerrarSesion(object? sender, EventArgs e)
        {
            MostrarLoginDesdeCierre();
        }

        private void CargarEnFormulario(UserControl control)
        {
            _vistaPrincipal.MostrarDashboard(control);
        }

        private void ActualizarTitulo(string titulo)
        {
            _vistaPrincipal.ActualizarTituloModulo(titulo);
        }
    }
}
