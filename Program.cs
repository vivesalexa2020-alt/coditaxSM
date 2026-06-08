namespace TaxisSMG
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            var vistaPrincipal = new TaxisSMG.Vistas.FormPrincipal();
            var presentadorPrincipal = new TaxisSMG.Presentadores.PresentadorPrincipal(vistaPrincipal);
            
            presentadorPrincipal.Iniciar();

            Application.Run(vistaPrincipal);
        }
    }
}