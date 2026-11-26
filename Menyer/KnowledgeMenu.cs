using DevCommandCenter.Modeller;
using DevCommandCenter.Tjanster;
using DevCommandCenter.Verktyg;

namespace DevCommandCenter.Menyer;

public class KnowledgeMenu
{
    private readonly KnowledgeService _knowledgeService;

    public KnowledgeMenu(
        KnowledgeService knowledgeService)
    {
        _knowledgeService = knowledgeService;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ConsoleHelper.ShowHeader(
                "C# Kunskapsbank");

            Console.WriteLine("1. Visa alla ämnen");
            Console.WriteLine("2. Sök");
            Console.WriteLine("3. Bläddra bland kategorier");
            Console.WriteLine("0. Tillbaka");

            Console.WriteLine();

            int choice =
                InputReader.ReadInt("Välj: ");

            switch (choice)
            {
                case 1:
                    ShowItems(
                        _knowledgeService.Items);
                    break;

                case 2:
                    Search();
                    break;

                case 3:
                    BrowseCategories();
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

    private void Search()
    {
        ConsoleHelper.ShowHeader(
            "Sök i kunskapsbanken");

        string searchTerm =
            InputReader.ReadRequiredString(
                "Sök: ");

        List<KnowledgeItem> results =
            _knowledgeService.Search(
                searchTerm);

        ShowItems(results);
    }

    private void BrowseCategories()
    {
        List<string> categories =
            _knowledgeService.GetCategories();

        ConsoleHelper.ShowHeader(
            "Kategorier");

        for (int i = 0;
             i < categories.Count;
             i++)
        {
            Console.WriteLine(
                $"{i + 1}. {categories[i]}");
        }

        Console.WriteLine("0. Tillbaka");
        Console.WriteLine();

        int choice =
            InputReader.ReadInt(
                "Välj kategori: ");

        if (choice == 0)
        {
            return;
        }

        if (choice < 1 ||
            choice > categories.Count)
        {
            ConsoleHelper.WriteError(
                "Ogiltig kategori.");

            ConsoleHelper.Pause();
            return;
        }

        string category =
            categories[choice - 1];

        List<KnowledgeItem> items =
            _knowledgeService
                .GetByCategory(category);

        ShowItems(items);
    }

    private void ShowItems(
        IEnumerable<KnowledgeItem> items)
    {
        List<KnowledgeItem> itemList =
            items.ToList();

        ConsoleHelper.ShowHeader(
            "Kunskapsämnen");

        if (itemList.Count == 0)
        {
            ConsoleHelper.WriteInfo(
                "Inga ämnen hittades.");

            ConsoleHelper.Pause();
            return;
        }

        for (int i = 0;
             i < itemList.Count;
             i++)
        {
            Console.WriteLine(
                $"{i + 1}. {itemList[i]}");
        }

        Console.WriteLine("0. Tillbaka");
        Console.WriteLine();

        int choice =
            InputReader.ReadInt(
                "Välj ämne: ");

        if (choice == 0)
        {
            return;
        }

        if (choice < 1 ||
            choice > itemList.Count)
        {
            ConsoleHelper.WriteError(
                "Ogiltigt ämne.");

            ConsoleHelper.Pause();
            return;
        }

        ShowDetails(
            itemList[choice - 1]);
    }

    private static void ShowDetails(
        KnowledgeItem item)
    {
        ConsoleHelper.ShowHeader(
            item.Title);

        ConsoleHelper.WriteInfo(
            $"Kategori: {item.Category}");

        Console.WriteLine();

        Console.WriteLine("FÖRKLARING");
        Console.WriteLine("----------");
        Console.WriteLine(
            item.Description);

        Console.WriteLine();

        Console.WriteLine("EXEMPEL");
        Console.WriteLine("-------");
        Console.WriteLine(
            item.Example);

        ConsoleHelper.Pause();
    }
}
