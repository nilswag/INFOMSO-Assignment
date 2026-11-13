using System.Reflection.Metadata.Ecma335;
using App.commands;

namespace App.io;

public class TextFileParser : IProgramIO
{
    public LinkedList<Command> Parse(string path)
    {
        if (!File.Exists(path))
            throw new Exception($"File {path} does not exist!");    
        
        string[] lines = File.ReadAllText(path).Split('\n');
        int index = 0;

        return ParseCommands(lines, ref index);
    }

    private static LinkedList<Command> ParseCommands(string[] lines, ref int index, bool isNested = false)
    {
        var commands = new LinkedList<Command>();

        while (index < lines.Length)
        {
            string line = lines[index].Trim(); // remove any leading or trailing white space

            if (string.IsNullOrWhiteSpace(line)) // don't parse empty lines
            {
                index++;
                continue;
            }

            string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries); // remove accidental whitespace when parsing parameters

            if (words[0].Equals("end", StringComparison.OrdinalIgnoreCase)) // handle nested code
            {
                if (!isNested)
                    throw new Exception($"Unexpected end at line {line}");

                if (words.Length != 1)
                    throw new Exception($"Incorrect parameters at line {line}");

                index++;
                return commands;
            }

            commands.AddLast(ParseCommand(words, lines, ref index));
        }

        return commands;
    }

    private static Command ParseCommand(string[] words, string[] lines, ref int index)
    {
        return words[0].ToLower() switch
        {
            "move" => ParseMove(words[1..], index),

            "repeat" => ParseRepeat(words[1..], lines, ref index),

            _ => throw new Exception($"Unknown command at line {index + 1}")
        };
    }

    private static Move ParseMove(string[] args, int index)
    {
        int line = index + 1;
        if (args.Length != 1)
            throw new Exception($"Incorrect parameters at line {line}");

        if (!Int32.TryParse(args[0], out int steps))
            throw new Exception($"Could not parse steps {args[0]} at line {line}");

        return new Move(steps);
    }

    private static Repeat ParseRepeat(string[] args, string[] lines, ref int index)
    {
        int line = index + 1;
        
        if (args.Length != 1)
            throw new Exception($"Incorrect parameters at line {line}");

        if (!Int32.TryParse(args[0], out int nrRepeats))
            throw new Exception($"Could not parse steps {args[0]} at line {line}");

        if (nrRepeats < 0)
            throw new Exception($"Invalid parameter {nrRepeats} at line {line}");

        return new Repeat(nrRepeats)
        {
            Body = ParseCommands(lines, ref index, true)
        };
    }

    public void Export(LinkedList<Command> commands)
    {
        throw new NotImplementedException();
    }
}