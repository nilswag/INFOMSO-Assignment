using App.commands;
using App.game;

namespace App.programs;

public class ExpertProgram : Program
{
    public ExpertProgram(GameState gameState) : base(gameState)
    {
        AvailableCommands.Add(typeof(Move));
        AvailableCommands.Add(typeof(Turn));
        AvailableCommands.Add(typeof(Repeat));
    }
}