using System.Globalization;
using CsvHelper;
using Spectre.Console;
using Spectre.Console.Rendering;
using Wpr.Lab09.RogueScreen;

AnsiConsole.Write(new FigletText("HERO FORGE").Color(Color.Cyan1));
AnsiConsole.MarkupLine("[grey]Kreator bohatera RPG[/]");
AnsiConsole.WriteLine();

var name = AnsiConsole.Ask<string>("Podaj imię bohatera:");

var heroClass = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]klasę[/] bohatera")
        .AddChoices("Wojownik", "Mag", "Łotrzyk"));

var race = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]rasę[/] bohatera")
        .AddChoices("Człowiek", "Elf", "Krasnolud"));

var skills = AnsiConsole.Prompt(
    new MultiSelectionPrompt<string>()
        .Title("Wybierz [green]umiejętności[/] bohatera")
        .NotRequired()
        .AddChoices("Odwaga", "Magia", "Skradanie", "Alchemia"));

var hero = Hero.Create(name, heroClass, race, skills);
var monsters = LoadMonsters();

AnsiConsole.Progress()
    .AutoClear(false)
    .Columns(
        new TaskDescriptionColumn(),
        new ProgressBarColumn(),
        new PercentageColumn())
    .Start(context =>
    {
        var identity = context.AddTask("Tożsamość");
        var statistics = context.AddTask("Statystyki");
        var equipment = context.AddTask("Wyposażenie");

        identity.Increment(100);
        statistics.Increment(100);
        equipment.Increment(100);
    });

AnsiConsole.MarkupLine("\n[bold green]Bohater jest gotowy do wyprawy![/]\n");

var heroPanel = new Panel(
    $"[bold cyan]{Markup.Escape(hero.Name)}[/]\n" +
    $"[grey]Rasa:[/] {Markup.Escape(hero.Race)}\n" +
    $"[grey]Klasa:[/] [yellow]{Markup.Escape(hero.ClassName)}[/]\n" +
    $"[grey]Umiejętności:[/] {Markup.Escape(string.Join(", ", hero.Skills))}")
{
    Header = new PanelHeader(" [bold]BOHATER[/] "),
    Border = BoxBorder.Rounded,
    Expand = true
};

var stats = new Table()
    .Border(TableBorder.Rounded)
    .AddColumn("[bold]Cecha[/]")
    .AddColumn("[bold]Wartość[/]")
    .AddColumn("[bold]Opis[/]");

stats.AddRow("Zdrowie", hero.Health.ToString(), "Punkty życia");
stats.AddRow("Siła", hero.Strength.ToString(), "Obrażenia fizyczne");
stats.AddRow("Zręczność", hero.Agility.ToString(), "Szybkość i unik");
stats.AddRow("Inteligencja", hero.Intelligence.ToString(), "Moc zaklęć");

var layout = new Grid()
    .AddColumn()
    .AddColumn()
    .AddRow(heroPanel, stats);

AnsiConsole.Write(layout);
AnsiConsole.WriteLine();

var chart = new BarChart()
    .Width(60)
    .Label("STATYSTYKI BOHATERA")
    .CenterLabel();

chart.AddItem("Siła", hero.Strength, Color.Red);
chart.AddItem("Zręczność", hero.Agility, Color.Green);
chart.AddItem("Inteligencja", hero.Intelligence, Color.Blue);

AnsiConsole.Write(chart);
AnsiConsole.WriteLine();
AnsiConsole.Write(new Rule("[bold red]WROGOWIE W OKOLICY[/]"));
AnsiConsole.WriteLine();

var enemyCards = monsters
    .Select(monster => new Panel(
        $"[bold {ThreatMarkupColor(monster.Threat)}]{Markup.Escape(monster.Symbol.ToString())}[/] " +
        $"[bold]{Markup.Escape(monster.Name)}[/]\n" +
        $"[grey]HP:[/] {monster.Health}\n" +
        $"[grey]Zagrożenie:[/] [{ThreatMarkupColor(monster.Threat)}]{Markup.Escape(monster.Threat)}[/]")
    {
        Header = new PanelHeader($" [bold]{Markup.Escape(monster.Name)}[/] "),
        Border = BoxBorder.Rounded,
        BorderStyle = new Style(ThreatColor(monster.Threat)),
        Expand = true
    })
    .ToList();

var enemyGrid = new Grid()
    .AddColumn()
    .AddColumn();

for (var index = 0; index < enemyCards.Count; index += 2)
{
    IRenderable secondCard = index + 1 < enemyCards.Count
        ? enemyCards[index + 1]
        : new Text(string.Empty);

    enemyGrid.AddRow(enemyCards[index], secondCard);
}

AnsiConsole.Write(enemyGrid);

static List<Monster> LoadMonsters()
{
    var path = Path.Combine(AppContext.BaseDirectory, "Data", "monsters.csv");
    using var reader = new StreamReader(path);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

    return csv.GetRecords<Monster>().ToList();
}

static Color ThreatColor(string threat) => threat switch
{
    "niski" => Color.Green,
    "średni" => Color.Yellow,
    "wysoki" => Color.Orange1,
    "krytyczny" => Color.Red,
    _ => Color.Grey
};

static string ThreatMarkupColor(string threat) => threat switch
{
    "niski" => "green",
    "średni" => "yellow",
    "wysoki" => "orange1",
    "krytyczny" => "red",
    _ => "grey"
};
