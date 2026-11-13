using App.game;
using App.parsing;

namespace App.commands;

public class Repeat(int nrRepeats) : CommandBody, IBuildable<Repeat>
{
    public int NrRepeats { get; } = nrRepeats;

    public static Repeat FromNode(Node node)
    {
        node.ExpectArgs(1);
        var repeat = new Repeat(node.IntArg(0));

        foreach (var child in node.Children)
            repeat.AddChild(CommandFactory.Build(child), node.ProgramType);

        return repeat;
    }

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