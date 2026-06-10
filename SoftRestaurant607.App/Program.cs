using SoftRestaurant607.App.Forms;
using SoftRestaurant607.Core.Configuration;
using SoftRestaurant607.Core.Data;

namespace SoftRestaurant607.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var settingsStore = new ConnectionSettingsStore(AppPaths.SettingsFilePath);
            var repository = new Sales607Repository();
            var settings = settingsStore.Load();

            if (!settings.IsValid())
            {
                using var connectionForm = new ConnectionSettingsForm(settingsStore, repository, settings);
                if (connectionForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                settings = connectionForm.CurrentSettings;
            }

            Application.Run(new MainForm(settingsStore, repository, settings));
        }
        catch (Exception ex)
        {
            LogStartupError(ex);
            MessageBox.Show(
                $"La aplicacion no pudo iniciar.\n\n{ex.Message}\n\nDetalle guardado en:\n{AppPaths.StartupLogPath}",
                "Error al iniciar Soft Restaurant 607",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static void LogStartupError(Exception ex)
    {
        Directory.CreateDirectory(AppPaths.SettingsDirectory);
        File.WriteAllText(
            AppPaths.StartupLogPath,
            $"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}{Environment.NewLine}{ex}");
    }
}
