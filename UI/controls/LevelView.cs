using App.game;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace UI.controls;

// https://docs.avaloniaui.net/docs/custom-controls/custom-drawn-controls
public class LevelView : Control
{
    private static readonly IBrush EmptyBrush = Brushes.White;
    private static readonly IBrush ObstacleBrush = Brushes.SandyBrown;
    private static readonly IPen GridPen = new Pen(Brushes.Gray, 1);
    private static readonly IBrush PathBrush = Brushes.Purple;
    private static readonly IBrush PlayerBrush = Brushes.SteelBlue;

    public static readonly StyledProperty<GameState?> GameStateProperty =
        AvaloniaProperty.Register<LevelView, GameState?>(nameof(GameState));

    public GameState? GameState
    {
        get => GetValue(GameStateProperty);
        set => SetValue(GameStateProperty, value);
    }

    static LevelView()
    {
        AffectsRender<LevelView>(GameStateProperty);
    }

    public override void Render(DrawingContext context)
    {
        if (GameState is null) return;

        var level = GameState.Level;
        var cellSize = Math.Min(Bounds.Width / level.Width, Bounds.Height / level.Height);
        var offset = new Point(
            (Bounds.Width - cellSize * level.Width) / 2,
            (Bounds.Height - cellSize * level.Height) / 2);

        Point CellCenter(int x, int y) => new(
            offset.X + (x + 0.5) * cellSize,
            offset.Y + (y + 0.5) * cellSize);

        for (var x = 0; x < level.Width; x++)
        {
            for (var y = 0; y < level.Height; y++)
            {
                var center = CellCenter(x, y);
                var cell = new Rect(center.X - cellSize / 2, center.Y - cellSize / 2, cellSize, cellSize);
                var brush = level[x, y] == TileType.Obstacle ? ObstacleBrush : EmptyBrush;
                context.DrawRectangle(brush, GridPen, cell);
            }
        }

        var player = GameState.Player;
        var pathPen = new Pen(PathBrush, cellSize / 6, lineCap: PenLineCap.Round);
        for (var i = 1; i < player.Path.Count; i++)
        {
            var from = player.Path[i - 1];
            var to = player.Path[i];
            context.DrawLine(pathPen, CellCenter(from.X, from.Y), CellCenter(to.X, to.Y));
        }

        var position = CellCenter(player.X, player.Y);
        var radius = cellSize / 3;
        context.DrawEllipse(PlayerBrush, null, position, radius, radius);

        var direction = player.Facing switch
        {
            Facing.North => new Vector(0, -1),
            Facing.East => new Vector(1, 0),
            Facing.South => new Vector(0, 1),
            _ => new Vector(-1, 0)
        };
        context.DrawEllipse(Brushes.White, null, position + direction * radius * 0.55, radius / 3, radius / 3);
    }
}
