using System.Xml.Serialization;

namespace SoftRestaurant607.Core.Configuration;

public sealed class ConnectionSettingsStore
{
    private readonly string _filePath;

    public ConnectionSettingsStore(string filePath)
    {
        _filePath = filePath;
    }

    public ConnectionSettings Load()
    {
        if (!File.Exists(_filePath))
        {
            return new ConnectionSettings();
        }

        var serializer = new XmlSerializer(typeof(ConnectionSettings));
        using var stream = File.OpenRead(_filePath);
        return serializer.Deserialize(stream) as ConnectionSettings ?? new ConnectionSettings();
    }

    public void Save(ConnectionSettings settings)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var serializer = new XmlSerializer(typeof(ConnectionSettings));
        using var stream = File.Create(_filePath);
        serializer.Serialize(stream, settings);
    }
}
