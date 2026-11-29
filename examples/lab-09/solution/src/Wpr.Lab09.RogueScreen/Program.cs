using System.Globalization;
using CsvHelper;
using Spectre.Console;
using Wpr.Lab09.RogueScreen;

var monsters = LoadMonsters();

var map = new Panel(new Markup(
    "[grey]########################[/]\n" +
    "[grey]#......[/][red]g[/][grey]...............#[/]\n" +
    "[grey]#.............[/][yellow]s[/][grey]........#[/]\n" +
    "[grey]#....[/][cyan]@[/][grey].................#[/]\n" +
    "[grey]#......................#[/]\n" +
    "[grey]########################[/]"))
{
    Header = new PanelHeader(" [bold cyan]PODZIEMIA / POZIOM 01[/] "),
    Border = BoxBorder.Double,
    Expand = true
};

var hero = new Panel(
    "[bold cyan]ARIA[/]\n" +
    "HP  [green]18 / 20[/]\n" +
    "ATK [yellow]6[/]\n" +
    "Pancerz [blue]3[/]\n\n" +
    "[grey]@ bohater  g/s/T przeciwnicy[/]")
{
    Header = new PanelHeader(" [bold]BOHATER[/] "),
    Border = BoxBorder.Rounded
};

var monsterTable = new Table()
    .Border(TableBorder.Simple)
    .AddColumn("[bold]Znak[/]")
    .AddColumn("[bold]Przeciwnik[/]")
    .AddColumn("[bold]HP[/]")
    .AddColumn("[bold]Zagrożenie[/]");

foreach (var monster in monsters)
{
    monsterTable.AddRow(
        Markup.Escape(monster.Symbol.ToString()),
        Markup.Escape(monster.Name),
        monster.Health.ToString(CultureInfo.InvariantCulture),
        Markup.Escape(monster.Threat));
}

var log = new Panel(
    "[grey]12:01[/] Wchodzisz do podziemi.\n" +
    "[grey]12:02[/] Słyszysz kroki za ścianą.\n" +
    "[grey]12:03[/] [yellow]Goblin zauważa bohatera.[/]")
{
    Header = new PanelHeader(" [bold]DZIENNIK[/] "),
    Border = BoxBorder.Rounded
};

var side = new Rows(hero, monsterTable);
var layout = new Grid()
    .AddColumn(new GridColumn().NoWrap())
    .AddColumn()
    .AddRow(map, side);

AnsiConsole.Write(new FigletText("ROGUE SCREEN").Color(Color.Cyan1));
AnsiConsole.Write(layout);
AnsiConsole.Write(log);

static List<Monster> LoadMonsters()
{
    var path = Path.Combine(AppContext.BaseDirectory, "Data", "monsters.csv");
    using var reader = new StreamReader(path);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
    return csv.GetRecords<Monster>().ToList();
}
