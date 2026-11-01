namespace App.commands;

public class Repeat(int nrRepeats) : CommandBody
{
    public int NrRepeats { get; } = nrRepeats;
    
    public override string ToString()
    {
        return $"Repeat {NrRepeats} times";
    }

    public override void Execute(Player player, Type programType)
    {
        for (var i = 0; i < NrRepeats; i++)
            ExecuteBody(player, programType);
    }
}