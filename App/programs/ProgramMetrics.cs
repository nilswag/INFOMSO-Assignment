using App.commands;

namespace App.programs;

/// <summary>Calculates command statistics for a program</summary>
public class ProgramMetrics(IEnumerable<Command> commands)
{
    public int NrCommands { get; } = CalculateCommands(commands);
    public int MaxNesting { get; } = CalculateNesting(commands);
    public int NrRepeats { get; } = CalculateRepeats(commands);

    private static int CalculateCommands(IEnumerable<Command> commands)
    {
        // Include nested command bodies in the total
        var count = 0;

        foreach (var command in commands)
        {
            count++;

            if (command is CommandBody body)
                count += CalculateCommands(body.Body);
        }

        return count;
    }

    private static int CalculateNesting(IEnumerable<Command> commands)
    {
        // Maximum nesting is the deepest body chain
        var count = 0;

        foreach (var command in commands)
        {
            if (command is CommandBody body)
                count = Math.Max(count, 1 + CalculateNesting(body.Body));
        }

        return count;
    }

    private static int CalculateRepeats(IEnumerable<Command> commands)
    {
        // Search nested bodies as well as top-level repeats
        var count = 0;

        foreach (var command in commands)
        {
            if (command is Repeat) count++;

            if (command is CommandBody body)
                count += CalculateRepeats(body.Body);
        }
        
        return count;
    }
}