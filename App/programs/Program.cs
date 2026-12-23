using App.commands;
using App.game;
using App.parsing;
using App.parsing.io;

namespace App.programs;

public abstract class Program(GameState gameState)
{
    protected LinkedList<Command> Commands = new();
    protected List<Type> AvailableCommands = [];
    public GameState GameState { get; } = gameState;

    public abstract void LoadProgram(string path);
    public abstract void Run();

    /// <summary>Adds a command when it is allowed by this program level</summary>
    public void AddCommand(Command command)
    {
        if (!AvailableCommands.Contains(command.GetType()))
            throw new Exception("Program does not support: " + command.GetType());
        
        Commands.AddLast(command);
    }

    /// <summary>Replaces the program command list with a parsed command list</summary>
    public void ImportCommands(LinkedList<Command> command)
    {
        Commands = command;
    }

    /// <summary>Calculates command nesting and repeat statistics</summary>
    public ProgramMetrics GetMetrics()
    {
        return new ProgramMetrics(Commands);
    }
}