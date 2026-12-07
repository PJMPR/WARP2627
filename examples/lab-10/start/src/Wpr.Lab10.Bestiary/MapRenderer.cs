namespace Wpr.Lab10.Bestiary;

public class MapRenderer
{
    public void Draw(Player player, List<Monster> monsters)
    {
        Console.WriteLine("=== RUINY / MAPA ZNAKOWA ===\n");

        for (int y = 0; y <= 9; y++)
        {
            for (int x = 0; x <= 11; x++)
            {
                Monster? monster = FindMonster(x, y, monsters);
                if (x == 0 || x == 11 || y == 0 || y == 9) Console.Write('#');
                else if (player.X == x && player.Y == y) Console.Write('@');
                else if (monster != null) Console.Write(monster.Symbol);
                else Console.Write('.');
            }

            Console.WriteLine();
        }
    }

    private Monster? FindMonster(int x, int y, List<Monster> monsters)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.X == x && monster.Y == y) return monster;
        }

        return null;
    }
}
