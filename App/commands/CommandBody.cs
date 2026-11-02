using System.Reflection.Metadata.Ecma335;
using App.game;
using App.programs;

namespace App.commands;

public abstract class CommandBody : Command
{
    private LinkedList<Command> _body = new();
    public IEnumerable<Command> Body { get => _body; }

    public void AddChild(Command command, Type programType)
    {
        if (command is CommandBody && programType != typeof(ExpertProgram))
        {
            Console.Error.WriteLine("Nested commands that have bodies are only allowed in expert programs.");
            return;
        } // perhaps throw exception
        
        _body.AddLast(command);
    }

    protected void ExecuteBody(GameState gameState, Type programType)
    {
        foreach (var cmd in _body)
            cmd.Execute(gameState, programType);
    }
}