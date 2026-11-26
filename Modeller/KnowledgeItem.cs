namespace DevCommandCenter.Modeller;

public class KnowledgeItem
{
    public string Title { get; }
    public string Category { get; }
    public string Description { get; }
    public string Example { get; }

    public KnowledgeItem(
        string title,
        string category,
        string description,
        string example)
    {
        Title = title;
        Category = category;
        Description = description;
        Example = example;
    }

    public override string ToString()
    {
        return $"{Title} [{Category}]";
    }
}
