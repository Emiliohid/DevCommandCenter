using DevCommandCenter.Modeller;

namespace DevCommandCenter.Tjanster;

public class KnowledgeService
{
    private readonly List<KnowledgeItem> _items = [];

    public IReadOnlyList<KnowledgeItem> Items =>
        _items;

    public KnowledgeService()
    {
        SeedKnowledge();
    }

    public List<KnowledgeItem> Search(
        string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return [];
        }

        return _items
            .Where(item =>
                item.Title.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase)
                ||
                item.Category.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase)
                ||
                item.Description.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(item => item.Title)
            .ToList();
    }

    public List<string> GetCategories()
    {
        return _items
            .Select(item => item.Category)
            .Distinct()
            .OrderBy(category => category)
            .ToList();
    }

    public List<KnowledgeItem> GetByCategory(
        string category)
    {
        return _items
            .Where(item =>
                item.Category.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(item => item.Title)
            .ToList();
    }

    private void Add(
        string title,
        string category,
        string description,
        string example)
    {
        _items.Add(
            new KnowledgeItem(
                title,
                category,
                description,
                example));
    }

    private void SeedKnowledge()
    {
        Add(
            "Variabler",
            "Grunder i C#",
            "Variabler används för att lagra värden. Datatypen bestämmer vilken typ av information variabeln kan innehålla.",
            """
            string name = "Emilio";
            int age = 25;
            double distance = 10.5;
            decimal money = 199.99m;
            bool active = true;
            """
        );

        Add(
            "String interpolation",
            "Grunder i C#",
            "String interpolation gör det möjligt att placera variabler och uttryck direkt i en textsträng genom att använda $ framför strängen.",
            """
            string name = "Emilio";
            int age = 25;

            Console.WriteLine(
                $"Namn: {name}, Ålder: {age}");
            """
        );

        Add(
            "if / else",
            "Villkor",
            "if och else används för att köra olika kod beroende på om ett villkor är sant eller falskt.",
            """
            if (age >= 18)
            {
                Console.WriteLine("Vuxen");
            }
            else
            {
                Console.WriteLine("Minderårig");
            }
            """
        );

        Add(
            "switch",
            "Villkor",
            "switch används när ett värde kan leda till flera olika alternativ. Det är vanligt i exempelvis menyer.",
            """
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Projekt");
                    break;

                case 2:
                    Console.WriteLine("Kunskapsbank");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val");
                    break;
            }
            """
        );

        Add(
            "Ternary operator",
            "Villkor",
            "Ternary operator ?: är ett kompakt sätt att välja mellan två värden beroende på ett villkor.",
            """
            string result =
                age >= 18
                    ? "Vuxen"
                    : "Minderårig";
            """
        );

        Add(
            "for-loop",
            "Loopar",
            "En for-loop används för att upprepa kod och är särskilt användbar när du behöver arbeta med ett index.",
            """
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {students[i]}");
            }
            """
        );

        Add(
            "foreach-loop",
            "Loopar",
            "foreach går igenom varje objekt i en collection utan att du själv behöver hantera index.",
            """
            foreach (Student student in students)
            {
                Console.WriteLine(student.Name);
            }
            """
        );

        Add(
            "while-loop",
            "Loopar",
            "En while-loop fortsätter att köra så länge ett villkor är sant. Den används ofta för konsolmenyer.",
            """
            bool running = true;

            while (running)
            {
                int choice =
                    InputReader.ReadInt("Välj: ");

                if (choice == 0)
                {
                    running = false;
                }
            }
            """
        );

        Add(
            "Metoder",
            "Metoder",
            "En metod samlar kod som utför en specifik uppgift. Metoder gör koden återanvändbar och minskar upprepning.",
            """
            static void SayHello(string name)
            {
                Console.WriteLine($"Hej {name}");
            }

            SayHello("Emilio");
            """
        );

        Add(
            "Returnera värde från metod",
            "Metoder",
            "En metod kan använda return för att skicka tillbaka ett resultat till den kod som anropade metoden.",
            """
            static int Add(int a, int b)
            {
                return a + b;
            }

            int result = Add(10, 20);

            Console.WriteLine(result);
            """
        );

        Add(
            "Parametrar",
            "Metoder",
            "Parametrar används för att skicka information till en metod när den anropas.",
            """
            static void PrintName(string name)
            {
                Console.WriteLine(name);
            }

            PrintName("Emilio");
            """
        );

        Add(
            "TryParse",
            "Input och validering",
            "TryParse försöker konvertera ett värde utan att kasta ett exception om konverteringen misslyckas. Det är mycket användbart för användarinput.",
            """
            if (int.TryParse(
                Console.ReadLine(),
                out int number))
            {
                Console.WriteLine(
                    $"Du skrev {number}");
            }
            else
            {
                Console.WriteLine(
                    "Ogiltigt nummer.");
            }
            """
        );

        Add(
            "out",
            "Metoder",
            "out gör det möjligt för en metod att tilldela ett värde till en variabel som blir tillgänglig utanför metoden. TryParse använder detta.",
            """
            bool success =
                int.TryParse(
                    "25",
                    out int number);

            Console.WriteLine(success);
            Console.WriteLine(number);
            """
        );

        Add(
            "List<T>",
            "Listor och collections",
            "List<T> lagrar flera värden eller objekt av samma typ. Listan kan växa och krympa under programmets körning.",
            """
            List<string> names = [];

            names.Add("Anna");
            names.Add("Erik");
            names.Add("Sara");

            names.Remove("Anna");

            Console.WriteLine(names.Count);
            """
        );

        Add(
            "Lista med objekt",
            "Listor och collections",
            "En List<T> kan innehålla objekt från dina egna klasser. Detta används mycket i objektorienterade program.",
            """
            List<Student> students = [];

            students.Add(
                new Student("Anna"));

            students.Add(
                new Student("Erik"));

            foreach (Student student in students)
            {
                Console.WriteLine(student);
            }
            """
        );

        Add(
            "IReadOnlyList",
            "Listor och collections",
            "IReadOnlyList låter andra delar av programmet läsa en collection utan att direkt kunna lägga till eller ta bort objekt.",
            """
            private readonly List<Student> _students = [];

            public IReadOnlyList<Student> Students =>
                _students;
            """
        );

        Add(
            "Klasser och objekt",
            "Objektorienterad programmering",
            "En klass fungerar som en mall för data och beteenden. Ett objekt är en faktisk instans av klassen.",
            """
            public class Student
            {
                public string Name { get; private set; }

                public Student(string name)
                {
                    Name = name;
                }
            }

            Student student =
                new("Anna");
            """
        );

        Add(
            "Constructor",
            "Objektorienterad programmering",
            "En constructor körs när ett objekt skapas och används för att ge objektet ett giltigt startläge.",
            """
            public class Student
            {
                public string Name { get; }

                public Student(string name)
                {
                    Name = name;
                }
            }

            Student student =
                new("Anna");
            """
        );

        Add(
            "Properties",
            "Objektorienterad programmering",
            "Properties beskriver information som tillhör ett objekt och styr hur informationen kan läsas eller förändras.",
            """
            public class Student
            {
                public string FirstName { get; }
                public string LastName { get; }

                public int Age
                {
                    get;
                    private set;
                }
            }
            """
        );

        Add(
            "Inkapsling",
            "Objektorienterad programmering",
            "Inkapsling innebär att ett objekt skyddar sitt interna tillstånd och själv kontrollerar hur informationen får förändras.",
            """
            public class BankAccount
            {
                public decimal Balance
                {
                    get;
                    private set;
                }

                public void Deposit(decimal amount)
                {
                    if (amount <= 0)
                    {
                        throw new ArgumentException(
                            "Beloppet måste vara större än 0.");
                    }

                    Balance += amount;
                }
            }
            """
        );

        Add(
            "private set",
            "Objektorienterad programmering",
            "private set innebär att andra klasser får läsa en property men att endast den egna klassen får ändra värdet.",
            """
            public decimal Balance
            {
                get;
                private set;
            }

            public void Deposit(decimal amount)
            {
                Balance += amount;
            }
            """
        );

        Add(
            "Relation mellan klasser",
            "OOP - Relationer",
            "Ett objekt kan innehålla en referens till ett annat objekt. På så sätt skapas en relation mellan klasser.",
            """
            public class Student
            {
                public Course? Course
                {
                    get;
                    private set;
                }

                public void Enroll(Course course)
                {
                    Course = course;
                }
            }

            public class Course
            {
                public string Name { get; }

                public Course(string name)
                {
                    Name = name;
                }
            }
            """
        );

        Add(
            "En-till-många-relation",
            "OOP - Relationer",
            "En-till-många innebär att ett objekt kan vara kopplat till flera andra objekt. Exempelvis kan en Course innehålla flera Student-objekt.",
            """
            public class Course
            {
                private readonly List<Student> _students = [];

                public IReadOnlyList<Student> Students =>
                    _students;

                public void AddStudent(Student student)
                {
                    if (!_students.Contains(student))
                    {
                        _students.Add(student);
                    }
                }
            }
            """
        );

        Add(
            "ToString override",
            "Objektorienterad programmering",
            "Genom att override ToString() bestämmer du hur ett objekt ska representeras som text.",
            """
            public override string ToString()
            {
                return $"{FirstName} {LastName}";
            }

            Console.WriteLine(student);
            """
        );

        Add(
            "Enum",
            "Objektorienterad programmering",
            "En enum används när ett värde endast ska kunna vara ett antal fördefinierade alternativ.",
            """
            public enum TransactionType
            {
                Deposit,
                Withdrawal
            }

            TransactionType type =
                TransactionType.Deposit;
            """
        );

        Add(
            "Arv",
            "Objektorienterad programmering",
            "Arv innebär att en klass kan ärva properties och metoder från en annan klass. Basklassen innehåller det gemensamma och subklassen det mer specifika.",
            """
            public class Person
            {
                public string Name
                {
                    get;
                    protected set;
                }
            }

            public class Student : Person
            {
                public int StudentId
                {
                    get;
                    private set;
                }
            }
            """
        );

        Add(
            "Abstract class",
            "Objektorienterad programmering",
            "En abstract klass används som basklass för andra klasser. Ett objekt kan inte skapas direkt från en abstract klass.",
            """
            public abstract class Exercise
            {
                public string Name { get; }

                protected Exercise(string name)
                {
                    Name = name;
                }

                public abstract void Perform();
            }
            """
        );

        Add(
            "virtual och override",
            "Objektorienterad programmering",
            "virtual gör det möjligt för en subklass att ersätta beteendet i en basklass. Subklassen använder override.",
            """
            public class Person
            {
                public virtual void ShowInfo()
                {
                    Console.WriteLine("Person");
                }
            }

            public class Student : Person
            {
                public override void ShowInfo()
                {
                    Console.WriteLine("Student");
                }
            }
            """
        );

        Add(
            "Interface",
            "Objektorienterad programmering",
            "Ett interface fungerar som ett kontrakt som beskriver vilka funktioner en klass måste implementera.",
            """
            public interface ISaveable
            {
                void Save();
            }

            public class Document : ISaveable
            {
                public void Save()
                {
                    Console.WriteLine(
                        "Dokumentet sparades.");
                }
            }
            """
        );

        Add(
            "readonly",
            "Objektorienterad programmering",
            "readonly används för fält som inte ska kunna ersättas efter att objektet har skapats.",
            """
            private readonly List<Student> _students = [];
            """
        );

        Add(
            "public och private",
            "Objektorienterad programmering",
            "public betyder att medlemmen kan användas utanför klassen. private betyder att medlemmen endast kan användas inifrån den egna klassen.",
            """
            public class Account
            {
                private decimal _balance;

                public decimal GetBalance()
                {
                    return _balance;
                }
            }
            """
        );

        Add(
            "protected",
            "Objektorienterad programmering",
            "protected innebär att medlemmen kan användas i den egna klassen och i klasser som ärver från den.",
            """
            public class Person
            {
                public string Name
                {
                    get;
                    protected set;
                }
            }
            """
        );

        Add(
            "static",
            "Objektorienterad programmering",
            "En static medlem tillhör själva klassen istället för ett specifikt objekt. Därför behöver du inte skapa ett objekt med new för att använda den.",
            """
            public static class Calculator
            {
                public static int Add(int a, int b)
                {
                    return a + b;
                }
            }

            int result =
                Calculator.Add(5, 10);
            """
        );

        Add(
            "Exceptions och try/catch",
            "Felhantering",
            "try/catch används för att hantera fel som kan uppstå när programmet körs istället för att låta hela programmet avslutas.",
            """
            try
            {
                int number =
                    int.Parse("Hej");
            }
            catch (FormatException ex)
            {
                Console.WriteLine(
                    $"Fel: {ex.Message}");
            }
            """
        );

        Add(
            "throw",
            "Felhantering",
            "throw används när din kod själv behöver signalera att något är fel eller att en regel har brutits.",
            """
            if (amount <= 0)
            {
                throw new ArgumentException(
                    "Beloppet måste vara större än 0.");
            }
            """
        );

        Add(
            "ArgumentNullException.ThrowIfNull",
            "Felhantering",
            "ThrowIfNull kontrollerar om ett objekt är null och kastar ett ArgumentNullException om objektet saknas.",
            """
            public void AddStudent(Student student)
            {
                ArgumentNullException.ThrowIfNull(
                    student);

                _students.Add(student);
            }
            """
        );

        Add(
            "null",
            "Grunder i C#",
            "null betyder att en referens inte pekar på något objekt. ? efter en referenstyp visar att variabeln får innehålla null.",
            """
            Student? student = null;

            if (student == null)
            {
                Console.WriteLine(
                    "Ingen student är vald.");
            }
            """
        );

        Add(
            "Null conditional operator ?.",
            "Grunder i C#",
            "?. försöker endast komma åt en medlem om objektet inte är null.",
            """
            Student? student = GetStudent();

            Console.WriteLine(
                student?.Name);
            """
        );

        Add(
            "Null coalescing operator ??",
            "Grunder i C#",
            "?? används för att ange ett reservvärde om värdet till vänster är null.",
            """
            string input =
                Console.ReadLine() ?? "";
            """
        );

        Add(
            "LINQ Where",
            "LINQ",
            "Where filtrerar en collection och returnerar objekten som uppfyller ett villkor.",
            """
            List<Student> adults =
                students
                    .Where(student =>
                        student.Age >= 18)
                    .ToList();
            """
        );

        Add(
            "LINQ Select",
            "LINQ",
            "Select används för att omvandla varje objekt i en collection till ett annat värde.",
            """
            List<string> names =
                students
                    .Select(student =>
                        student.Name)
                    .ToList();
            """
        );

        Add(
            "LINQ FirstOrDefault",
            "LINQ",
            "FirstOrDefault hämtar det första objektet som uppfyller ett villkor. Om inget hittas returneras standardvärdet.",
            """
            Student? student =
                students.FirstOrDefault(
                    student =>
                        student.Name == "Anna");
            """
        );

        Add(
            "LINQ Any",
            "LINQ",
            "Any kontrollerar om minst ett objekt i en collection uppfyller ett villkor.",
            """
            bool exists =
                students.Any(student =>
                    student.Name == "Anna");
            """
        );

        Add(
            "LINQ OrderBy",
            "LINQ",
            "OrderBy sorterar en collection efter ett valt värde.",
            """
            List<Student> sorted =
                students
                    .OrderBy(student =>
                        student.Name)
                    .ToList();
            """
        );

        Add(
            "LINQ Distinct",
            "LINQ",
            "Distinct tar bort duplicerade värden från en collection.",
            """
            List<string> categories =
                items
                    .Select(item =>
                        item.Category)
                    .Distinct()
                    .ToList();
            """
        );

        Add(
            "LINQ Count",
            "LINQ",
            "Count kan användas för att räkna hur många objekt som uppfyller ett villkor.",
            """
            int adults =
                students.Count(student =>
                    student.Age >= 18);
            """
        );

        Add(
            "Lambda-uttryck",
            "LINQ",
            "Ett lambda-uttryck är en kompakt funktion som ofta används tillsammans med LINQ. Vänster sida är parametern och höger sida beskriver uttrycket.",
            """
            students.Where(
                student => student.Age >= 18);
            """
        );

        Add(
            "DateTime",
            "Datatyper",
            "DateTime används för att representera datum och tid.",
            """
            DateTime now =
                DateTime.Now;

            Console.WriteLine(
                now.ToString(
                    "yyyy-MM-dd HH:mm"));
            """
        );

        Add(
            "TimeSpan",
            "Datatyper",
            "TimeSpan representerar en tidsperiod eller skillnaden mellan två tidpunkter.",
            """
            DateTime start =
                DateTime.Now;

            DateTime end =
                start.AddHours(2);

            TimeSpan duration =
                end - start;

            Console.WriteLine(
                duration.TotalHours);
            """
        );

        Add(
            "decimal, double och int",
            "Datatyper",
            "int används för heltal, double används ofta för decimaltal och mätvärden och decimal är särskilt lämpligt för pengar.",
            """
            int age = 25;

            double distance = 10.5;

            decimal price = 199.95m;
            """
        );

        Add(
            "String.IsNullOrWhiteSpace",
            "Input och validering",
            "String.IsNullOrWhiteSpace kontrollerar om en string är null, tom eller endast innehåller blanksteg.",
            """
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(
                    "Namn måste anges.");
            }
            """
        );

        Add(
            "Expression-bodied member",
            "C# Syntax",
            "=> kan användas för korta properties eller metoder som direkt returnerar ett uttryck.",
            """
            public double Pace =>
                Duration > 0
                    ? Distance / Duration
                    : 0;
            """
        );

        Add(
            "Object initializer",
            "C# Syntax",
            "En object initializer gör det möjligt att tilldela properties samtidigt som ett objekt skapas.",
            """
            Student student = new()
            {
                FirstName = "Anna",
                LastName = "Andersson"
            };
            """
        );

        Add(
            "new() och target-typed new",
            "C# Syntax",
            "När C# redan känner till typen kan du ofta skriva new() utan att upprepa klassnamnet.",
            """
            List<Student> students = new();

            Student student =
                new("Anna");
            """
        );

        Add(
            "Namespace",
            "Projektstruktur",
            "Namespace används för att organisera klasser och förhindra namnkonflikter mellan olika delar av programmet.",
            """
            namespace DevCommandCenter.Modeller;

            public class DevProject
            {
            }
            """
        );

        Add(
            "using",
            "Projektstruktur",
            "using gör typer från ett annat namespace tillgängliga utan att hela namespace-namnet behöver skrivas varje gång.",
            """
            using DevCommandCenter.Modeller;

            DevProject project =
                new(
                    "FitTrack",
                    @"C:\Projects\FitTrack",
                    "Träningsapplikation");
            """
        );

        Add(
            "Separation of concerns",
            "Programstruktur",
            "Separation of concerns innebär att olika delar av programmet får tydliga ansvarsområden. Menyer hanterar presentation, services hanterar logik och models representerar data.",
            """
            // Menu
            // Hanterar användargränssnitt.

            // Service
            // Hanterar logik.

            // Model
            // Representerar data.
            """
        );

        Add(
            "Single Responsibility Principle",
            "Programstruktur",
            "Single Responsibility Principle innebär att en klass bör ha ett tydligt huvudsakligt ansvar.",
            """
            ProjectService
            // Hanterar projekt.

            CommandService
            // Kör externa kommandon.

            ProjectMenu
            // Hanterar projektens meny.
            """
        );

        Add(
            "Dependency Injection",
            "Programstruktur",
            "Dependency Injection innebär att en klass får sina beroenden utifrån istället för att själv skapa dem.",
            """
            public class ProjectMenu
            {
                private readonly ProjectService
                    _projectService;

                public ProjectMenu(
                    ProjectService projectService)
                {
                    _projectService =
                        projectService;
                }
            }
            """
        );
    }
}
