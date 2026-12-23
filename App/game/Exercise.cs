namespace App.game;

public class Exercise(string name, Level level, IReadOnlyList<(int, int)> path, (int, int) goal)
{
    public string Name { get; } = name;
    public Level level { get; } = level;
    public IReadOnlyList<(int, int)> Path { get; } = path;
    public (int, int) Goal { get; } = goal;

    /// <summary>Loads level data and derives the path and goal from a text map</summary>
    public static Exercise FromFile(string file)
    {
        string[] rows = [.. File.ReadAllLines(file).Where(r => r.Length > 0)];
        var path = new List<(int, int)>();
        (int, int) goal = (rows[0].Length - 1, rows.Length - 1);

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] is 'o' or 'x') path.Add((x, y));
                if (rows[y][x] == 'x') goal = (x, y);
            }
        }

        return new Exercise(
            System.IO.Path.GetFileNameWithoutExtension(file),
            new Level(rows[0].Length, rows.Length),
            path,
            goal
        );
    }

    public bool IsOnPath(int x, int y)
    {
        return Path.Contains((x, y));
    }
}