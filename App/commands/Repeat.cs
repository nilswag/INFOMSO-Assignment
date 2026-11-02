using App.game;

namespace App.commands;

public class Repeat(int nrRepeats) : CommandBody
{
    public int NrRepeats { get; } = nrRepeats;
    
    public override void Execute(GameState gameState, Type programType)
    {
        for (var i = 0; i < NrRepeats; i++)
            ExecuteBody(gameState, programType);
    }

    public override string ToString()
    {
        return $"Repeat {NrRepeats} times";
    }
}