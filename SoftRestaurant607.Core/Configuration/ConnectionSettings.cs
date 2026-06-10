namespace SoftRestaurant607.Core.Configuration;

public sealed class ConnectionSettings
{
    public string Server { get; set; } = string.Empty;

    public string Database { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool UseIntegratedSecurity { get; set; }

    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(Server) || string.IsNullOrWhiteSpace(Database))
        {
            return false;
        }

        if (UseIntegratedSecurity)
        {
            return true;
        }

        return !string.IsNullOrWhiteSpace(UserName);
    }

    public string ToConnectionString()
    {
        if (!UseIntegratedSecurity)
        {
            return $"Data Source={Server};Initial Catalog={Database};User ID={UserName};Password={Password};Integrated Security=False;TrustServerCertificate=True;Persist Security Info=False;MultipleActiveResultSets=False";
        }

        return $"Data Source={Server};Initial Catalog={Database};Integrated Security=True;TrustServerCertificate=True;Persist Security Info=False;MultipleActiveResultSets=False";
    }
}
