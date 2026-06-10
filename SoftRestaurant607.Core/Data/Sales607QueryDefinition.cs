namespace SoftRestaurant607.Core.Data;

public static class Sales607QueryDefinition
{
    public const string CommandText = """
        select
            cancelado,
            estacion,
            folio,
            convert(date, fecha) as fecha,
            ncf,
            clientes.nombre,
            rfc,
            subtotal,
            TOTALIMPUESTO1,
            total,
            efectivo,
            tarjeta,
            vales,
            otros,
            propina
        from cheques
        left join clientes on clientes.idcliente = cheques.idcliente
        where fecha >= @desde
          and fecha < @hastaExclusiva
        order by fecha, folio
        """;
}
