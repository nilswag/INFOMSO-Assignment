using App.commands;
using App.game;

namespace App.programs;

public class AdvancedProgram : Program
{  
    public AdvancedProgram(GameState gameState) : base(gameState)
    {
        AvailableCommands.Add(typeof(Move));
        AvailableCommands.Add(typeof(Turn));
        AvailableCommands.Add(typeof(Repeat));
    }
}