using App.commands;
using App.game;
using App.parsing;
using App.parsing.io;

namespace App.programs;

public class AdvancedProgram : Program
{  
    public AdvancedProgram(GameState gameState) : base(gameState)
    {
        AvailableCommands.Add(typeof(Move));
        AvailableCommands.Add(typeof(Turn));
        AvailableCommands.Add(typeof(Repeat));
        AvailableCommands.Add(typeof(RepeatUntil));
    }

    public override void Run()
    {
        foreach (var cmd in Commands)
        {
            GameState.Trace.Add(cmd.ToString());
            cmd.Execute(GameState, typeof(AdvancedProgram));
        }
    }

    public override void LoadProgram(string path)
    {
        var parser = new TextFileParser();
        Commands = CommandFactory.BuildAll(parser.Read(typeof(AdvancedProgram), path));
    }
}