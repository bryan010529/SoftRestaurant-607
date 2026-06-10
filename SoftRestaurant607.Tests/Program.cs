using SoftRestaurant607.Core.Configuration;
using SoftRestaurant607.Core.Data;
using SoftRestaurant607.Core.Domain;

var tests = new (string Name, Action Execute)[]
{
    ("DateRangeExtensions crea un fin exclusivo al siguiente dia", ShouldBuildExclusiveEndRange),
    ("DateRangeExtensions rechaza rango invertido", ShouldRejectInvalidDateRange),
    ("ConnectionSettings construye cadena SQL con usuario y clave", ShouldBuildSqlConnectionString),
    ("ConnectionSettings soporta seguridad integrada", ShouldBuildIntegratedSecurityConnectionString),
    ("ConnectionSettingsStore guarda y recupera configuracion", ShouldPersistConnectionSettings),
    ("Sales607QueryDefinition contiene filtros correctos", ShouldExposeExpectedSales607Query),
};

var failures = new List<string>();

foreach (var test in tests)
{
    try
    {
        test.Execute();
        Console.WriteLine($"[OK] {test.Name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{test.Name}: {ex.Message}");
        Console.WriteLine($"[FAIL] {test.Name}");
    }
}

if (failures.Count > 0)
{
    Console.Error.WriteLine("Fallaron pruebas:");
    foreach (var failure in failures)
    {
        Console.Error.WriteLine($" - {failure}");
    }

    Environment.Exit(1);
}

static void ShouldBuildExclusiveEndRange()
{
    var range = DateRangeExtensions.ToInclusiveDayRange(
        new DateTime(2026, 6, 1, 12, 0, 0),
        new DateTime(2026, 6, 10, 0, 0, 0));

    AssertEqual(new DateTime(2026, 6, 1, 0, 0, 0), range.FromInclusive, "Fecha desde");
    AssertEqual(new DateTime(2026, 6, 11, 0, 0, 0), range.ToExclusive, "Fecha hasta exclusiva");
}

static void ShouldRejectInvalidDateRange()
{
    try
    {
        _ = DateRangeExtensions.ToInclusiveDayRange(
            new DateTime(2026, 6, 11),
            new DateTime(2026, 6, 10));
    }
    catch (ArgumentException)
    {
        return;
    }

    throw new Exception("Se esperaba ArgumentException para un rango invalido.");
}

static void ShouldBuildSqlConnectionString()
{
    var settings = new ConnectionSettings
    {
        Server = "SRVSQL",
        Database = "SoftRestaurant",
        UserName = "sa",
        Password = "1234",
        UseIntegratedSecurity = false,
    };

    var connectionString = settings.ToConnectionString();

    AssertContains(connectionString, "Data Source=SRVSQL");
    AssertContains(connectionString, "Initial Catalog=SoftRestaurant");
    AssertContains(connectionString, "User ID=sa");
    AssertContains(connectionString, "Password=1234");
    AssertContains(connectionString, "Integrated Security=False");
}

static void ShouldBuildIntegratedSecurityConnectionString()
{
    var settings = new ConnectionSettings
    {
        Server = "LOCALHOST\\SQLEXPRESS",
        Database = "SoftRestaurant",
        UseIntegratedSecurity = true,
    };

    var connectionString = settings.ToConnectionString();

    AssertContains(connectionString, "Integrated Security=True");
    AssertDoesNotContain(connectionString, "User ID=");
}

static void ShouldPersistConnectionSettings()
{
    var tempFile = Path.Combine(Path.GetTempPath(), $"softrestaurant607-{Guid.NewGuid():N}.json");

    try
    {
        var store = new ConnectionSettingsStore(tempFile);
        var settings = new ConnectionSettings
        {
            Server = "SQL01",
            Database = "SoftRestaurant",
            UserName = "usuario",
            Password = "clave",
            UseIntegratedSecurity = false,
        };

        store.Save(settings);
        var loaded = store.Load();

        AssertEqual(settings.Server, loaded.Server, "Servidor");
        AssertEqual(settings.Database, loaded.Database, "Base de datos");
        AssertEqual(settings.UserName, loaded.UserName, "Usuario");
        AssertEqual(settings.Password, loaded.Password, "Clave");
        AssertEqual(settings.UseIntegratedSecurity, loaded.UseIntegratedSecurity, "Seguridad integrada");
    }
    finally
    {
        if (File.Exists(tempFile))
        {
            File.Delete(tempFile);
        }
    }
}

static void ShouldExposeExpectedSales607Query()
{
    var query = Sales607QueryDefinition.CommandText;

    AssertDoesNotContain(query, "ncf <> ''");
    AssertContains(query, "fecha >= @desde");
    AssertContains(query, "fecha < @hastaExclusiva");
    AssertContains(query, "convert(date, fecha) as fecha");
    AssertContains(query, "left join clientes on clientes.idcliente = cheques.idcliente");
}

static void AssertEqual<T>(T expected, T actual, string label)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new Exception($"{label}: esperado [{expected}] pero fue [{actual}].");
    }
}

static void AssertContains(string value, string expectedFragment)
{
    if (!value.Contains(expectedFragment, StringComparison.OrdinalIgnoreCase))
    {
        throw new Exception($"No se encontro el fragmento esperado [{expectedFragment}] en [{value}].");
    }
}

static void AssertDoesNotContain(string value, string fragment)
{
    if (value.Contains(fragment, StringComparison.OrdinalIgnoreCase))
    {
        throw new Exception($"No se esperaba encontrar el fragmento [{fragment}] en [{value}].");
    }
}
