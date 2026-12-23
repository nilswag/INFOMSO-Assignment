using System.Collections;

namespace App.parsing.io;

public class TextFileParser : IProgramIO
{
    private static readonly HashSet<string> BlockNames = [
        "repeat", "repeatuntil", "if"
    ];

    private static bool IsBlock(string name) => BlockNames.Contains(name);

    /// <summary>Reads a program file and converts command blocks into nodes</summary>
    public List<Node> Read(Type programType, string path)
    {
        if (!File.Exists(path))
            throw new Exception($"File {path} does not exist");
        
        string[] lines = File.ReadAllLines(path);
        int index = 0;
        return ReadBlock(programType, lines, ref index, false);
    }

    private static List<Node> ReadBlock(Type programType, string[] lines, ref int index, bool isNested)
    {
        // Recursively read blocks until the matching end line
        var nodes = new List<Node>();

        while (index < lines.Length)
        {
            string line = lines[index].Trim().ToLower();
            int lineNumber = index + 1;
            index++;

            if (line.Length == 0) continue;
            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (tokens[0].Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                if (!isNested) throw new Exception($"Unexpected 'end' at line {lineNumber}");
                if (tokens.Length != 1) throw new Exception($"'end' takes no arguments (line {lineNumber})");
                return nodes;
            }

            // Nested blocks read their own body
            var children = IsBlock(tokens[0])
                ? ReadBlock(programType, lines, ref index, true)
                : [];

            nodes.Add(new Node(programType, tokens[0].ToLower(), tokens[1..], children));
        }

        return nodes;
    }

    public void Write(Type programType, string path, List<Node> nodes)
    {
        
    }
}