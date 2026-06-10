using DevExpress.XtraEditors;
using SoftRestaurant607.Core.Configuration;
using SoftRestaurant607.Core.Data;

namespace SoftRestaurant607.App.Forms;

public sealed class ConnectionSettingsForm : Form
{
    private static readonly string ConnectionErrorLogPath =
        Path.Combine(AppPaths.SettingsDirectory, "connection-error.log");

    private readonly ConnectionSettingsStore _settingsStore;
    private readonly Sales607Repository _repository;
    private readonly TextEdit _serverTextEdit;
    private readonly TextEdit _databaseTextEdit;
    private readonly TextEdit _userNameTextEdit;
    private readonly TextEdit _passwordTextEdit;
    private readonly CheckEdit _integratedSecurityCheckEdit;
    private readonly SimpleButton _testButton;
    private readonly SimpleButton _saveButton;
    private readonly SimpleButton _cancelButton;

    public ConnectionSettingsForm(
        ConnectionSettingsStore settingsStore,
        Sales607Repository repository,
        ConnectionSettings currentSettings)
    {
        _settingsStore = settingsStore;
        _repository = repository;
        CurrentSettings = CloneSettings(currentSettings);

        Text = "Configuracion de conexion";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 290);

        var titleLabel = new LabelControl
        {
            Text = "Configura la conexion a la base de datos de Soft Restaurant",
            Appearance = { Font = new Font("Segoe UI", 11F, FontStyle.Bold) },
            AutoSizeMode = LabelAutoSizeMode.None,
            Bounds = new Rectangle(18, 18, 470, 24),
        };

        var serverLabel = CreateLabel("Servidor", 18, 62);
        var databaseLabel = CreateLabel("Base de datos", 18, 102);
        var integratedLabel = CreateLabel("Autenticacion", 18, 142);
        var userLabel = CreateLabel("Usuario", 18, 182);
        var passwordLabel = CreateLabel("Clave", 18, 222);

        _serverTextEdit = CreateTextEdit(150, 58, 330);
        _databaseTextEdit = CreateTextEdit(150, 98, 330);
        _integratedSecurityCheckEdit = new CheckEdit
        {
            Text = "Usar autenticacion integrada de Windows",
            Bounds = new Rectangle(150, 138, 330, 28),
        };
        _integratedSecurityCheckEdit.CheckedChanged += (_, _) => UpdateAuthenticationMode();

        _userNameTextEdit = CreateTextEdit(150, 178, 330);
        _passwordTextEdit = CreateTextEdit(150, 218, 330);
        _passwordTextEdit.Properties.UseSystemPasswordChar = true;

        _testButton = new SimpleButton
        {
            Text = "Probar conexion",
            Bounds = new Rectangle(150, 250, 120, 30),
        };
        _testButton.Click += (_, _) => TestConnection();

        _saveButton = new SimpleButton
        {
            Text = "Guardar",
            Bounds = new Rectangle(278, 250, 98, 30),
        };
        _saveButton.Click += (_, _) => SaveSettings();

        _cancelButton = new SimpleButton
        {
            Text = "Cancelar",
            Bounds = new Rectangle(382, 250, 98, 30),
        };
        _cancelButton.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.AddRange(
        [
            titleLabel,
            serverLabel,
            databaseLabel,
            integratedLabel,
            userLabel,
            passwordLabel,
            _serverTextEdit,
            _databaseTextEdit,
            _integratedSecurityCheckEdit,
            _userNameTextEdit,
            _passwordTextEdit,
            _testButton,
            _saveButton,
            _cancelButton,
        ]);

        LoadSettings(CurrentSettings);
    }

    public ConnectionSettings CurrentSettings { get; private set; }

    private static ConnectionSettings CloneSettings(ConnectionSettings settings)
    {
        return new ConnectionSettings
        {
            Server = settings.Server,
            Database = settings.Database,
            UserName = settings.UserName,
            Password = settings.Password,
            UseIntegratedSecurity = settings.UseIntegratedSecurity,
        };
    }

    private static LabelControl CreateLabel(string text, int x, int y)
    {
        return new LabelControl
        {
            Text = text,
            Bounds = new Rectangle(x, y + 7, 120, 18),
        };
    }

    private static TextEdit CreateTextEdit(int x, int y, int width)
    {
        return new TextEdit
        {
            Bounds = new Rectangle(x, y, width, 26),
        };
    }

    private ConnectionSettings ReadSettingsFromForm()
    {
        return new ConnectionSettings
        {
            Server = _serverTextEdit.Text.Trim(),
            Database = _databaseTextEdit.Text.Trim(),
            UserName = _userNameTextEdit.Text.Trim(),
            Password = _passwordTextEdit.Text,
            UseIntegratedSecurity = _integratedSecurityCheckEdit.Checked,
        };
    }

    private void LoadSettings(ConnectionSettings settings)
    {
        _serverTextEdit.Text = settings.Server;
        _databaseTextEdit.Text = settings.Database;
        _userNameTextEdit.Text = settings.UserName;
        _passwordTextEdit.Text = settings.Password;
        _integratedSecurityCheckEdit.Checked = settings.UseIntegratedSecurity;
        UpdateAuthenticationMode();
    }

    private void SaveSettings()
    {
        var settings = ReadSettingsFromForm();
        if (!settings.IsValid())
        {
            XtraMessageBox.Show(
                "Debes indicar servidor, base de datos y credenciales si no usas seguridad integrada.",
                "Datos incompletos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            UseWaitCursor = true;
            _repository.TestConnection(settings);
            _settingsStore.Save(settings);
            CurrentSettings = settings;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            LogConnectionError("guardar", ex);
            XtraMessageBox.Show(
                $"No fue posible guardar la conexion.\n\n{ex.Message}\n\nDetalle guardado en:\n{ConnectionErrorLogPath}",
                "Error de conexion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void TestConnection()
    {
        var settings = ReadSettingsFromForm();
        if (!settings.IsValid())
        {
            XtraMessageBox.Show(
                "Completa los datos de conexion antes de probar.",
                "Datos incompletos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            UseWaitCursor = true;
            _repository.TestConnection(settings);
            XtraMessageBox.Show(
                "La conexion fue exitosa.",
                "Conexion correcta",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            LogConnectionError("probar", ex);
            XtraMessageBox.Show(
                $"La conexion fallo.\n\n{ex.Message}\n\nDetalle guardado en:\n{ConnectionErrorLogPath}",
                "Error de conexion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void UpdateAuthenticationMode()
    {
        var enabled = !_integratedSecurityCheckEdit.Checked;
        _userNameTextEdit.Enabled = enabled;
        _passwordTextEdit.Enabled = enabled;
    }

    private static void LogConnectionError(string operation, Exception ex)
    {
        Directory.CreateDirectory(AppPaths.SettingsDirectory);
        File.WriteAllText(
            ConnectionErrorLogPath,
            $"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}" +
            $"Operacion: {operation}{Environment.NewLine}{Environment.NewLine}{ex}");
    }
}
