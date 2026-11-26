using System.Text.Json;

namespace DevCommandCenter.Tjanster;

public class JsonService
{
    private readonly JsonSerializerOptions _options =
        new()
        {
            WriteIndented = true
        };

    public void Save<T>(
        string filePath,
        List<T> data)
    {
        string? directory =
            Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json =
            JsonSerializer.Serialize(
                data,
                _options);

        File.WriteAllText(
            filePath,
            json);
    }

    public List<T> Load<T>(
        string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        string json =
            File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<T>>(
                   json,
                   _options)
               ?? [];
    }
}
