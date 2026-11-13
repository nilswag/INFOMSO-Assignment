using System.Collections;

namespace App.parsing;

public class TextFileParser : IProgramIO
{
    private static readonly HashSet<string> BlockNames = [
        "repeat", "repeatuntil", "if"
    ];

    private static bool IsBlock(string name) => BlockNames.Contains(name);

    public List<Node> Read(string path)
    {
        if (!File.Exists(path))
            throw new Exception($"File {path} does not exist");
        
        string[] lines = File.ReadAllLines(path);
        int index = 0;
        return ReadBlock(lines, ref index, false);
    }

    private static List<Node> ReadBlock(string[] lines, ref int index, bool isNested)
    {
        var nodes = new List<Node>();

        while (index < lines.Length)
        {
            string line = lines[index].Trim();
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

            var children = IsBlock(tokens[0])
                ? ReadBlock(lines, ref index, true)
                : new List<Node>();

            nodes.Add(new Node(tokens[0].ToLower(), tokens[1..], children));
        }

        if (isNested)
            throw new Exception("Missing 'end' before end of file");

        return nodes;
    }

    public void Write(string path, List<Node> nodes)
    {
        
    }
}