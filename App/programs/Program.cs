using App.commands;
using App.game;

namespace App.programs;

public abstract class Program(GameState gameState)
{
    protected LinkedList<Command> Commands = new();
    protected List<Type> AvailableCommands = [];
    protected GameState GameState = gameState;

    public virtual void Run()
    {
        foreach (var cmd in Commands)
            cmd.Execute(GameState, cmd.GetType());
    }

    public void AddCommand(Command command)
    {
        if (!AvailableCommands.Contains(command.GetType()))
            throw new Exception("Program does not support: " + command.GetType());
        
        Commands.AddLast(command);
    }

    public void ImportCommands(LinkedList<Command> command)
    {
        Commands = command;
    }

    public ProgramMetrics GetMetrics()
    {
        return new ProgramMetrics(Commands);
    }
}