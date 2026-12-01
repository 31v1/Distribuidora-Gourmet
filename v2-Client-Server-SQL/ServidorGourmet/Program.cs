using System.Globalization;
namespace ServidorGourmet
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Para ver si el calendario cambia de idioma
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-CR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-CR");

            Application.Run(new InicioSistema());
        }
    }
}