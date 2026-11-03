using App.commands;
using App.game;

namespace App.programs;

public class BasicProgram : Program
{
    public BasicProgram(GameState gameState) : base(gameState)
    {
        AvailableCommands.Add(typeof(Move));
        AvailableCommands.Add(typeof(Turn));
    }
}