namespace SoftRestaurant607.Core.Data;

public sealed class Sales607Row
{
    public bool Cancelado { get; set; }

    public string Estacion { get; set; } = string.Empty;

    public int Folio { get; set; }

    public DateTime Fecha { get; set; }

    public string Ncf { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Rfc { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal TotalImpuesto { get; set; }

    public decimal Total { get; set; }

    public decimal Efectivo { get; set; }

    public decimal Tarjeta { get; set; }

    public decimal Vales { get; set; }

    public decimal Otros { get; set; }

    public decimal Propina { get; set; }
}
