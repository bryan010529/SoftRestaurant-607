using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using SoftRestaurant607.App.Reporting;
using SoftRestaurant607.Core.Configuration;
using SoftRestaurant607.Core.Data;
using SoftRestaurant607.Core.Domain;

namespace SoftRestaurant607.App.Forms;

public sealed class MainForm : Form
{
    private readonly ConnectionSettingsStore _settingsStore;
    private readonly Sales607Repository _repository;
    private ConnectionSettings _settings;
    private readonly DateEdit _fromDateEdit;
    private readonly DateEdit _toDateEdit;
    private readonly SimpleButton _queryButton;
    private readonly SimpleButton _exportButton;
    private readonly SimpleButton _printButton;
    private readonly SimpleButton _connectionButton;
    private readonly GridControl _gridControl;
    private readonly GridView _gridView;
    private readonly LabelControl _hintLabel;
    private IReadOnlyList<Sales607Row> _currentRows = Array.Empty<Sales607Row>();

    public MainForm(ConnectionSettingsStore settingsStore, Sales607Repository repository, ConnectionSettings settings)
    {
        _settingsStore = settingsStore;
        _repository = repository;
        _settings = settings;

        Text = "Soft Restaurant 607";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        var topPanel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 120,
        };

        var fromLabel = CreateLabel("Desde", 18, 18);
        var toLabel = CreateLabel("Hasta", 220, 18);

        _fromDateEdit = CreateDateEdit(18, 42);
        _toDateEdit = CreateDateEdit(220, 42);

        _queryButton = CreateButton("Consultar", 430, 40, 110);
        _exportButton = CreateButton("Exportar Excel", 548, 40, 120);
        _printButton = CreateButton("Imprimir", 676, 40, 110);
        _connectionButton = CreateButton("Conexion", 794, 40, 110);

        _queryButton.Click += (_, _) => LoadData();
        _exportButton.Click += (_, _) => ExportExcel();
        _printButton.Click += (_, _) => PrintReport();
        _connectionButton.Click += (_, _) => EditConnection();

        _hintLabel = new LabelControl
        {
            Text = "Para abarcar un mes completo en la fecha hasta, puedes usar el primer dia del siguiente mes.",
            Appearance = { Font = new Font("Segoe UI", 10F, FontStyle.Bold) },
            Bounds = new Rectangle(18, 80, 920, 24),
        };

        topPanel.Controls.AddRange(
        [
            fromLabel,
            toLabel,
            _fromDateEdit,
            _toDateEdit,
            _queryButton,
            _exportButton,
            _printButton,
            _connectionButton,
            _hintLabel,
        ]);

        _gridControl = new GridControl
        {
            Dock = DockStyle.Fill,
        };

        _gridView = new GridView(_gridControl)
        {
            OptionsBehavior = { Editable = false, ReadOnly = true },
            OptionsView =
            {
                ShowAutoFilterRow = true,
                ShowGroupPanel = false,
            },
        };

        _gridControl.MainView = _gridView;
        _gridControl.ViewCollection.Add(_gridView);

        Controls.Add(_gridControl);
        Controls.Add(topPanel);

        ConfigureGridColumns();
        SetDefaultDates();
        UpdateActionButtons();
    }

    private static LabelControl CreateLabel(string text, int x, int y)
    {
        return new LabelControl
        {
            Text = text,
            Bounds = new Rectangle(x, y, 100, 18),
        };
    }

    private static DateEdit CreateDateEdit(int x, int y)
    {
        var dateEdit = new DateEdit
        {
            Bounds = new Rectangle(x, y, 190, 28),
        };

        dateEdit.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.False;
        dateEdit.Properties.DisplayFormat.FormatString = "d";
        dateEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dateEdit.Properties.EditFormat.FormatString = "d";
        dateEdit.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        return dateEdit;
    }

    private static SimpleButton CreateButton(string text, int x, int y, int width)
    {
        return new SimpleButton
        {
            Text = text,
            Bounds = new Rectangle(x, y, width, 30),
        };
    }

    private void ConfigureGridColumns()
    {
        _gridView.Columns.Clear();
        AddColumn(nameof(Sales607Row.Cancelado), "cancelado", 80);
        AddColumn(nameof(Sales607Row.Estacion), "estacion", 80);
        AddColumn(nameof(Sales607Row.Folio), "folio", 70);
        AddColumn(nameof(Sales607Row.Fecha), "fecha", 90);
        AddColumn(nameof(Sales607Row.Ncf), "ncf", 95);
        AddColumn(nameof(Sales607Row.Nombre), "nombre", 180);
        AddColumn(nameof(Sales607Row.Rfc), "rfc", 110);
        AddColumn(nameof(Sales607Row.Subtotal), "subtotal", 90);
        AddColumn(nameof(Sales607Row.TotalImpuesto), "TOTALIMPUESTO1", 110);
        AddColumn(nameof(Sales607Row.Total), "total", 90);
        AddColumn(nameof(Sales607Row.Efectivo), "efectivo", 90);
        AddColumn(nameof(Sales607Row.Tarjeta), "tarjeta", 90);
        AddColumn(nameof(Sales607Row.Vales), "vales", 90);
        AddColumn(nameof(Sales607Row.Otros), "otros", 90);
        AddColumn(nameof(Sales607Row.Propina), "propina", 90);
    }

    private void AddColumn(string fieldName, string caption, int width)
    {
        var column = _gridView.Columns.AddVisible(fieldName, caption);
        column.Width = width;

        if (fieldName == nameof(Sales607Row.Fecha))
        {
            column.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            column.DisplayFormat.FormatString = "d";
        }

        if (fieldName is nameof(Sales607Row.Subtotal)
            or nameof(Sales607Row.TotalImpuesto)
            or nameof(Sales607Row.Total)
            or nameof(Sales607Row.Efectivo)
            or nameof(Sales607Row.Tarjeta)
            or nameof(Sales607Row.Vales)
            or nameof(Sales607Row.Otros)
            or nameof(Sales607Row.Propina))
        {
            column.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            column.DisplayFormat.FormatString = "n2";
        }
    }

    private void EditConnection()
    {
        using var form = new ConnectionSettingsForm(_settingsStore, _repository, _settings);
        if (form.ShowDialog() == DialogResult.OK)
        {
            _settings = form.CurrentSettings;
        }
    }

    private void ExportExcel()
    {
        if (_currentRows.Count == 0)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"SoftRestaurant607-{_fromDateEdit.DateTime:yyyyMMdd}-{_toDateEdit.DateTime:yyyyMMdd}.xlsx",
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _gridControl.ExportToXlsx(dialog.FileName);
            XtraMessageBox.Show(
                $"Archivo exportado correctamente.\n\n{dialog.FileName}",
                "Exportacion completada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"No se pudo exportar a Excel.\n\n{ex.Message}",
                "Error de exportacion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void LoadData()
    {
        try
        {
            var range = DateRangeExtensions.ToInclusiveDayRange(_fromDateEdit.DateTime, _toDateEdit.DateTime);
            UseWaitCursor = true;
            _currentRows = _repository.GetRows(_settings, range);
            _gridControl.DataSource = _currentRows.ToList();
            _gridView.BestFitColumns();
            UpdateActionButtons();

            if (_currentRows.Count == 0)
            {
                XtraMessageBox.Show(
                    "La consulta no devolvio datos para el rango seleccionado.",
                    "Sin resultados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (ArgumentException ex)
        {
            XtraMessageBox.Show(
                ex.Message,
                "Rango invalido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"No fue posible consultar la informacion.\n\n{ex.Message}",
                "Error de consulta",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void PrintReport()
    {
        if (_currentRows.Count == 0)
        {
            return;
        }

        var report = new Sales607Report(_currentRows, _fromDateEdit.DateTime.Date, _toDateEdit.DateTime.Date);
        var tool = new ReportPrintTool(report);
        tool.ShowRibbonPreviewDialog();
    }

    private void SetDefaultDates()
    {
        var today = DateTime.Today;
        _fromDateEdit.DateTime = new DateTime(today.Year, today.Month, 1);
        _toDateEdit.DateTime = today;
    }

    private void UpdateActionButtons()
    {
        var hasRows = _currentRows.Count > 0;
        _exportButton.Enabled = hasRows;
        _printButton.Enabled = hasRows;
    }
}
