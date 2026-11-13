namespace App.parsing;

public record Node(string Name, string[] Args, List<Node> Nodes);

public static class NodeArgs
{
    public static void Require(Node node, int count)
    {
        if (node.Args.Length != count)
            throw new Exception($"'{node.Name}' expects {count} argument(s), got {node.Args.Length}");
    }

    public static int Int(Node node, int i )
    {
        if (!int.TryParse(node.Args[i], out int value))
            throw new Exception($"'{node.Name}' argument {i + 1} must be an integer, got '{node.Args[i]}'");
        return value;
    }

    public static void RequireNoBody(Node node)
    {
        if (node.Nodes.Count != 0)
            throw new Exception($"'{node.Name}' cannot have a body");
    }
}