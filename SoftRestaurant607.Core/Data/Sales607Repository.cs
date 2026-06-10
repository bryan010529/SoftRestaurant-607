using SoftRestaurant607.Core.Configuration;
using SoftRestaurant607.Core.Domain;

#if NET48
using SqlCommand = System.Data.SqlClient.SqlCommand;
using SqlConnection = System.Data.SqlClient.SqlConnection;
using SqlDataReader = System.Data.SqlClient.SqlDataReader;
#else
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;
#endif

namespace SoftRestaurant607.Core.Data;

public sealed class Sales607Repository
{
    public void TestConnection(ConnectionSettings settings)
    {
        using var connection = new SqlConnection(settings.ToConnectionString());
        connection.Open();
    }

    public IReadOnlyList<Sales607Row> GetRows(ConnectionSettings settings, QueryDateRange dateRange)
    {
        var rows = new List<Sales607Row>();

        using var connection = new SqlConnection(settings.ToConnectionString());
        using var command = new SqlCommand(Sales607QueryDefinition.CommandText, connection);
        command.Parameters.AddWithValue("@desde", dateRange.FromInclusive);
        command.Parameters.AddWithValue("@hastaExclusiva", dateRange.ToExclusive);

        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new Sales607Row
            {
                Cancelado = ReadBoolean(reader, "cancelado"),
                Estacion = ReadString(reader, "estacion"),
                Folio = ReadInt32(reader, "folio"),
                Fecha = ReadDateTime(reader, "fecha"),
                Ncf = ReadString(reader, "ncf"),
                Nombre = ReadString(reader, "nombre"),
                Rfc = ReadString(reader, "rfc"),
                Subtotal = ReadDecimal(reader, "subtotal"),
                TotalImpuesto = ReadDecimal(reader, "TOTALIMPUESTO1"),
                Total = ReadDecimal(reader, "total"),
                Efectivo = ReadDecimal(reader, "efectivo"),
                Tarjeta = ReadDecimal(reader, "tarjeta"),
                Vales = ReadDecimal(reader, "vales"),
                Otros = ReadDecimal(reader, "otros"),
                Propina = ReadDecimal(reader, "propina"),
            });
        }

        return rows;
    }

    private static bool ReadBoolean(SqlDataReader reader, string columnName)
    {
        var value = reader[columnName];
        return value != DBNull.Value && Convert.ToBoolean(value);
    }

    private static DateTime ReadDateTime(SqlDataReader reader, string columnName)
    {
        var value = reader[columnName];
        return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
    }

    private static decimal ReadDecimal(SqlDataReader reader, string columnName)
    {
        var value = reader[columnName];
        return value == DBNull.Value ? 0m : Convert.ToDecimal(value);
    }

    private static int ReadInt32(SqlDataReader reader, string columnName)
    {
        var value = reader[columnName];
        return value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static string ReadString(SqlDataReader reader, string columnName)
    {
        var value = reader[columnName];
        return value == DBNull.Value ? string.Empty : Convert.ToString(value) ?? string.Empty;
    }
}
