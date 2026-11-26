using System.Diagnostics;
using DevCommandCenter.Modeller;

namespace DevCommandCenter.Tjanster;

public class CommandService
{
    public void OpenInVsCode(DevProject project)
    {
        ValidateProjectPath(project);

        StartProcess(
            "code",
            ".",
            project.Path);
    }

    public void RunProject(DevProject project)
    {
        ValidateProjectPath(project);

        StartProcess(
            "dotnet",
            "run",
            project.Path);
    }

    public void BuildProject(DevProject project)
    {
        ValidateProjectPath(project);

        StartProcess(
            "dotnet",
            "build",
            project.Path);
    }

    public void CleanProject(DevProject project)
    {
        ValidateProjectPath(project);

        StartProcess(
            "dotnet",
            "clean",
            project.Path);
    }

    public void RestoreProject(DevProject project)
    {
        ValidateProjectPath(project);

        StartProcess(
            "dotnet",
            "restore",
            project.Path);
    }

    public void OpenFolder(DevProject project)
    {
        ValidateProjectPath(project);

        Process.Start(
            new ProcessStartInfo
            {
                FileName = project.Path,
                UseShellExecute = true
            });
    }

    public void OpenTerminal(DevProject project)
    {
        ValidateProjectPath(project);

        Process.Start(
            new ProcessStartInfo
            {
                FileName = "powershell.exe",
                WorkingDirectory = project.Path,
                UseShellExecute = true
            });
    }

    private static void StartProcess(
        string fileName,
        string arguments,
        string workingDirectory)
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = true
        };

        Process.Start(startInfo);
    }

    private static void ValidateProjectPath(
        DevProject project)
    {
        ArgumentNullException.ThrowIfNull(project);

        if (!Directory.Exists(project.Path))
        {
            throw new DirectoryNotFoundException(
                $"Katalogen hittades inte: {project.Path}");
        }
    }
}
