using DevCommandCenter.Modeller;

namespace DevCommandCenter.Tjanster;

public class ProjectService
{
    private readonly JsonService _jsonService;

    private readonly string _filePath;

    private readonly List<DevProject> _projects;

    public IReadOnlyList<DevProject> Projects =>
        _projects;

    public ProjectService(
        JsonService jsonService)
    {
        _jsonService = jsonService;

        _filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "projects.json");

        _projects =
            _jsonService.Load<DevProject>(
                _filePath);
    }

    public void AddProject(
        DevProject project)
    {
        ArgumentNullException.ThrowIfNull(
            project);

        bool alreadyExists =
            _projects.Any(existingProject =>
                existingProject.Path.Equals(
                    project.Path,
                    StringComparison.OrdinalIgnoreCase));

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                "Ett projekt med denna sökväg finns redan.");
        }

        _projects.Add(project);

        SaveProjects();
    }

    public bool RemoveProject(
        DevProject project)
    {
        ArgumentNullException.ThrowIfNull(
            project);

        bool removed =
            _projects.Remove(project);

        if (removed)
        {
            SaveProjects();
        }

        return removed;
    }

    public DevProject? GetProject(
        int index)
    {
        if (index < 0 ||
            index >= _projects.Count)
        {
            return null;
        }

        return _projects[index];
    }

    public List<DevProject> Search(
        string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(
                searchTerm))
        {
            return [];
        }

        return _projects
            .Where(project =>
                project.Name.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase)
                ||
                project.Description.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void UpdateProjectDescription(
        DevProject project,
        string description)
    {
        ArgumentNullException.ThrowIfNull(
            project);

        project.UpdateDescription(
            description);

        SaveProjects();
    }

    private void SaveProjects()
    {
        _jsonService.Save(
            _filePath,
            _projects);
    }
}
