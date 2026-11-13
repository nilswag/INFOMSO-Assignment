using System.Reflection.Metadata.Ecma335;
using App.game;
using App.programs;

namespace App.commands;

public abstract class CommandBody : Command
{
    public LinkedList<Command> Body = new();

    public void AddChild(Command command, Type programType)
    {
        if (command is CommandBody && programType != typeof(ExpertProgram))
            throw new Exception("Nested commands that have bodies are only allowed in expert programs.");
        
        Body.AddLast(command);
    }

    protected void ExecuteBody(GameState gameState, Type programType)
    {
        foreach (var cmd in Body)
        {
            gameState.Trace.Add(cmd.ToString());
            cmd.Execute(gameState, programType);
        }
    }
}