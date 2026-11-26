using DevCommandCenter.Modeller;
using DevCommandCenter.Tjanster;
using DevCommandCenter.Verktyg;

namespace DevCommandCenter.Menyer;

public class ProjectMenu
{
    private readonly ProjectService _projectService;
    private readonly CommandService _commandService;

    public ProjectMenu(
        ProjectService projectService,
        CommandService commandService)
    {
        _projectService = projectService;
        _commandService = commandService;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ConsoleHelper.ShowHeader(
                "Projekt");

            Console.WriteLine("1. Visa projekt");
            Console.WriteLine("2. Lägg till projekt");
            Console.WriteLine("3. Välj projekt");
            Console.WriteLine("4. Sök projekt");
            Console.WriteLine("0. Tillbaka");
            Console.WriteLine();

            int choice =
                InputReader.ReadInt("Välj: ");

            switch (choice)
            {
                case 1:
                    ShowProjects();
                    break;

                case 2:
                    AddProject();
                    break;

                case 3:
                    SelectProject();
                    break;

                case 4:
                    SearchProjects();
                    break;

                case 0:
                    running = false;
                    break;

                default:
                    ConsoleHelper.WriteError(
                        "Ogiltigt val.");

                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private void ShowProjects()
    {
        ConsoleHelper.ShowHeader(
            "Mina projekt");

        PrintProjects(
            _projectService.Projects);

        ConsoleHelper.Pause();
    }

    private void AddProject()
    {
        ConsoleHelper.ShowHeader(
            "Lägg till projekt");

        string name =
            InputReader.ReadRequiredString(
                "Namn: ");

        string path =
            InputReader.ReadRequiredString(
                "Sökväg: ");

        string description =
            InputReader.ReadString(
                "Beskrivning: ");

        try
        {
            DevProject project =
                new(name, path, description);

            _projectService.AddProject(project);

            ConsoleHelper.WriteSuccess(
                "Projektet har lagts till.");
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError(
                ex.Message);
        }

        ConsoleHelper.Pause();
    }

    private void SelectProject()
    {
        ConsoleHelper.ShowHeader(
            "Välj projekt");

        if (_projectService.Projects.Count == 0)
        {
            ConsoleHelper.WriteInfo(
                "Det finns inga projekt.");

            ConsoleHelper.Pause();
            return;
        }

        PrintProjects(
            _projectService.Projects);

        Console.WriteLine();

        int choice =
            InputReader.ReadInt(
                "Välj projekt: ");

        DevProject? project =
            _projectService.GetProject(
                choice - 1);

        if (project == null)
        {
            ConsoleHelper.WriteError(
                "Ogiltigt projekt.");

            ConsoleHelper.Pause();
            return;
        }

        ShowProjectActions(project);
    }

    private void SearchProjects()
    {
        ConsoleHelper.ShowHeader(
            "Sök projekt");

        string search =
            InputReader.ReadRequiredString(
                "Sök: ");

        List<DevProject> results =
            _projectService.Search(search);

        Console.WriteLine();

        PrintProjects(results);

        ConsoleHelper.Pause();
    }

    private void ShowProjectActions(
        DevProject project)
    {
        bool running = true;

        while (running)
        {
            ConsoleHelper.ShowHeader(
                project.Name);

            Console.WriteLine(
                $"Sökväg: {project.Path}");

            Console.WriteLine(
                $"Beskrivning: {project.Description}");

            Console.WriteLine();

            Console.WriteLine("1. Öppna i VS Code");
            Console.WriteLine("2. Kör projekt");
            Console.WriteLine("3. Bygg projekt");
            Console.WriteLine("4. Rensa projekt");
            Console.WriteLine("5. Återställ projekt");
            Console.WriteLine("6. Öppna mapp");
            Console.WriteLine("7. Öppna terminal");
            Console.WriteLine("8. Uppdatera beskrivning");
            Console.WriteLine("9. Ta bort projekt");
            Console.WriteLine("0. Tillbaka");

            Console.WriteLine();

            int choice =
                InputReader.ReadInt(
                    "Välj: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        _commandService
                            .OpenInVsCode(project);
                        break;

                    case 2:
                        _commandService
                            .RunProject(project);
                        break;

                    case 3:
                        _commandService
                            .BuildProject(project);
                        break;

                    case 4:
                        _commandService
                            .CleanProject(project);
                        break;

                    case 5:
                        _commandService
                            .RestoreProject(project);
                        break;

                    case 6:
                        _commandService
                            .OpenFolder(project);
                        break;

                    case 7:
                        _commandService
                            .OpenTerminal(project);
                        break;

                    case 8:
                        UpdateDescription(project);
                        break;

                    case 9:
                        RemoveProject(project);
                        running = false;
                        break;

                    case 0:
                        running = false;
                        break;

                    default:
                        ConsoleHelper.WriteError(
                            "Ogiltigt val.");

                        ConsoleHelper.Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteError(
                    ex.Message);

                ConsoleHelper.Pause();
            }
        }
    }

    private void UpdateDescription(
    DevProject project)
    {
        string description =
            InputReader.ReadString(
            "Ny beskrivning: ");

        _projectService
        .UpdateProjectDescription(
            project,
            description);

        ConsoleHelper.WriteSuccess(
            "Beskrivningen har uppdaterats.");

        ConsoleHelper.Pause();
    }

    private void RemoveProject(
        DevProject project)
    {
        bool removed =
            _projectService.RemoveProject(
                project);

        if (removed)
        {
            ConsoleHelper.WriteSuccess(
                "Projektet har tagits bort.");
        }
        else
        {
            ConsoleHelper.WriteError(
                "Projektet kunde inte tas bort.");
        }

        ConsoleHelper.Pause();
    }

    private static void PrintProjects(
        IEnumerable<DevProject> projects)
    {
        List<DevProject> projectList =
            projects.ToList();

        if (projectList.Count == 0)
        {
            ConsoleHelper.WriteInfo(
                "Inga projekt hittades.");

            return;
        }

        for (int i = 0;
             i < projectList.Count;
             i++)
        {
            Console.WriteLine(
                $"{i + 1}. {projectList[i]}");
        }
    }
}
