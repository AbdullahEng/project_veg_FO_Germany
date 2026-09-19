using System;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using FruchtOase.Configuration;
using FruchtOase.Data;
using FruchtOase.Forms;

namespace FruchtOase
{
    internal static class Program
    {
        private const string Title = "Frucht-Oase";

        [STAThread]
        private static void Main()
        {
            // The UI and the invoices are German: use German number, date and currency formats
            // regardless of the Windows language (e.g. "2,49 €" and "19.09.2026").
            var culture = new CultureInfo("de-DE", false);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ShowUnexpectedError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => ShowUnexpectedError(e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ShopSettings settings;
            try
            {
                settings = ShopSettings.Load();
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowError("Die Konfigurationsdatei (FruchtOase.exe.config) ist fehlerhaft.\n\n" + ex.Message);
                return;
            }

            var repository = new AccessShopRepository(settings.DatabasePath);
            if (!TryOpenDatabase(repository))
            {
                return;
            }

            Application.Run(new MainForm(repository, settings));
        }

        private static bool TryOpenDatabase(AccessShopRepository repository)
        {
            try
            {
                repository.EnsureCreated();
                repository.GetNextInvoiceNumber();
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is OleDbException || ex is InvalidOperationException || ex is COMException
                      || ex is IOException || ex is UnauthorizedAccessException))
                {
                    throw;
                }

                string bitness = Environment.Is64BitProcess ? "64-Bit" : "32-Bit";
                ShowError(
                    "Die Datenbank konnte nicht geöffnet werden:\n" + repository.DatabasePath + "\n\n"
                    + ex.Message + "\n\n"
                    + "Falls der Anbieter „" + AccessShopRepository.ProviderName + "“ fehlt, installieren Sie bitte die "
                    + "„Microsoft Access Database Engine 2016 Redistributable“ in der " + bitness + "-Version.");
                return false;
            }
        }

        private static void ShowUnexpectedError(Exception ex)
        {
            ShowError("Ein unerwarteter Fehler ist aufgetreten.\n\n" + (ex == null ? "Unbekannter Fehler." : ex.Message));
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
