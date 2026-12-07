namespace Wpr.Lab10.Bestiary;

public class Game
{
    private List<Monster> monsters;
    private MapRenderer renderer;
    private Player player;
    private bool playing;

    public Game()
    {
        monsters = new MonsterLoader().Load();
        renderer = new MapRenderer();
        player = new Player(1, 1);
        playing = true;
    }

    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (playing)
        {
            Console.Clear();
            renderer.Draw(player, monsters);
            Console.WriteLine("Strzałki/WASD — ruch | Q — koniec");
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Q) playing = false;
            else
            {
                player.Move(key);
                ShowEncounter();
            }
        }
    }

    private void ShowEncounter()
    {
        Monster? monster = FindMonster(player.X, player.Y);
        if (monster != null)
        {
            Console.WriteLine("\nSpotykasz: " + monster.Name);
            Console.WriteLine("Punkty życia: " + monster.Health);
            Console.ReadKey(true);
        }
    }

    private Monster? FindMonster(int x, int y)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.X == x && monster.Y == y) return monster;
        }

        return null;
    }
}
