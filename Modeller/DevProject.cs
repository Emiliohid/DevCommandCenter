using System.Text.Json.Serialization;

namespace DevCommandCenter.Modeller;

public class DevProject
{
    public string Name { get; private set; }
    public string Path { get; private set; }
    public string Description { get; private set; }

    [JsonConstructor]
    public DevProject(
        string name,
        string path,
        string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Projektnamnet får inte vara tomt.");
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException(
                "Projektets sökväg får inte vara tom.");
        }

        Name = name.Trim();
        Path = path.Trim();
        Description = description?.Trim() ?? "";
    }

    public void UpdateDescription(
        string description)
    {
        Description =
            description?.Trim() ?? "";
    }

    public override string ToString()
    {
        return $"{Name} - {Description}";
    }
}
