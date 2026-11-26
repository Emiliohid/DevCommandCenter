using DevCommandCenter.Verktyg;

namespace DevCommandCenter.Menyer;

public class MainMenu
{
    private readonly ProjectMenu _projectMenu;
    private readonly KnowledgeMenu _knowledgeMenu;

    public MainMenu(
        ProjectMenu projectMenu,
        KnowledgeMenu knowledgeMenu)
    {
        _projectMenu = projectMenu;
        _knowledgeMenu = knowledgeMenu;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ConsoleHelper.ShowHeader(
                "Dev Command Center");

            Console.WriteLine("1. Projekt");
            Console.WriteLine("2. C# Kunskapsbank");
            Console.WriteLine("0. Avsluta");
            Console.WriteLine();

            int choice =
                InputReader.ReadInt("Välj: ");

            switch (choice)
            {
                case 1:
                    _projectMenu.Run();
                    break;

                case 2:
                    _knowledgeMenu.Run();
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
}
