using App.commands;
using App.game;
using App.parsing;
using App.parsing.io;

namespace App.programs;

public class BasicProgram : Program
{
    public BasicProgram(GameState gameState) : base(gameState)
    {
        AvailableCommands.Add(typeof(Move));
        AvailableCommands.Add(typeof(Turn));
    }

    public override void Run()
    {
        foreach (var cmd in Commands)
        {
            GameState.Trace.Add(cmd.ToString());
            cmd.Execute(GameState, typeof(BasicProgram));
        }
    }

    public override void LoadProgram(string path)
    {
        var parser = new TextFileParser();
        Commands = CommandFactory.BuildAll(parser.Read(typeof(BasicProgram), path));
    }
}