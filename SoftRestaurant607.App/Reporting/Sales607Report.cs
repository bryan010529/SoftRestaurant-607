using DevExpress.Drawing.Printing;
using DevExpress.XtraReports.UI;
using SoftRestaurant607.Core.Data;

namespace SoftRestaurant607.App.Reporting;

public sealed class Sales607Report : XtraReport
{
    public Sales607Report(IReadOnlyList<Sales607Row> rows, DateTime fromDate, DateTime toDate)
    {
        DataSource = rows.ToList();
        Landscape = true;
        PaperKind = DXPaperKind.Legal;

        Bands.Add(new TopMarginBand());
        Bands.Add(new BottomMarginBand());

        var reportHeader = new ReportHeaderBand
        {
            HeightF = 70,
        };
        reportHeader.Controls.Add(new XRLabel
        {
            Text = "Soft Restaurant 607",
            BoundsF = new RectangleF(0, 0, 900, 28),
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft,
        });
        reportHeader.Controls.Add(new XRLabel
        {
            Text = $"Desde: {fromDate:dd/MM/yyyy}  Hasta: {toDate:dd/MM/yyyy}",
            BoundsF = new RectangleF(0, 34, 900, 20),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft,
        });
        Bands.Add(reportHeader);

        var pageHeader = new PageHeaderBand
        {
            HeightF = 26,
        };
        pageHeader.Controls.Add(CreateHeaderTable());
        Bands.Add(pageHeader);

        var detailBand = new DetailBand
        {
            HeightF = 22,
        };
        detailBand.Controls.Add(CreateDetailTable());
        Bands.Add(detailBand);
    }

    private static XRTable CreateHeaderTable()
    {
        var table = CreateBaseTable();
        var row = new XRTableRow();

        row.Cells.AddRange(
        [
            CreateHeaderCell("cancelado", 0.9f),
            CreateHeaderCell("estacion", 0.9f),
            CreateHeaderCell("folio", 0.8f),
            CreateHeaderCell("fecha", 1.0f),
            CreateHeaderCell("ncf", 1.0f),
            CreateHeaderCell("nombre", 1.6f),
            CreateHeaderCell("rfc", 1.2f),
            CreateHeaderCell("subtotal", 1.0f),
            CreateHeaderCell("TOTALIMPUESTO1", 1.2f),
            CreateHeaderCell("total", 1.0f),
            CreateHeaderCell("efectivo", 1.0f),
            CreateHeaderCell("tarjeta", 1.0f),
            CreateHeaderCell("vales", 1.0f),
            CreateHeaderCell("otros", 1.0f),
            CreateHeaderCell("propina", 1.0f),
        ]);

        table.Rows.Add(row);
        return table;
    }

    private static XRTable CreateDetailTable()
    {
        var table = CreateBaseTable();
        var row = new XRTableRow();

        row.Cells.AddRange(
        [
            CreateDetailCell("Iif([Cancelado], 'Si', 'No')", 0.9f),
            CreateDetailCell("[Estacion]", 0.9f),
            CreateDetailCell("[Folio]", 0.8f),
            CreateDetailCell("FormatString('{0:dd/MM/yyyy}', [Fecha])", 1.0f),
            CreateDetailCell("[Ncf]", 1.0f),
            CreateDetailCell("[Nombre]", 1.6f),
            CreateDetailCell("[Rfc]", 1.2f),
            CreateDetailCell("FormatString('{0:n2}', [Subtotal])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [TotalImpuesto])", 1.2f),
            CreateDetailCell("FormatString('{0:n2}', [Total])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [Efectivo])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [Tarjeta])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [Vales])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [Otros])", 1.0f),
            CreateDetailCell("FormatString('{0:n2}', [Propina])", 1.0f),
        ]);

        table.Rows.Add(row);
        return table;
    }

    private static XRTable CreateBaseTable()
    {
        return new XRTable
        {
            BoundsF = new RectangleF(0, 0, 1300, 22),
            Font = new Font("Segoe UI", 7.5F),
            Borders = DevExpress.XtraPrinting.BorderSide.All,
            BorderWidth = 0.5f,
        };
    }

    private static XRTableCell CreateHeaderCell(string text, float weight)
    {
        return new XRTableCell
        {
            Text = text,
            Weight = weight,
            BackColor = Color.LightSteelBlue,
            Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
            TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
        };
    }

    private static XRTableCell CreateDetailCell(string expression, float weight)
    {
        var cell = new XRTableCell
        {
            Weight = weight,
            TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
        };
        cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", expression));
        return cell;
    }
}
