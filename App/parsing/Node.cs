namespace App.parsing;

public record Node(string Name, string[] Args, List<Node> Children)
{
    public static Node Leaf(string name, params string[] args) => 
        new(name, args, []);

    public static Node Branch(string name, params Node[] children) =>
        new(name, [], [.. children]); // case for conditions

    public void ExpectArgs(int count)
    {
        if (Args.Length != count)
            throw new Exception($"'{Name}' expects {count} argument(s), got {Args.Length}");
    }

    public void ExpectChildren(int count)
    {
        if (Children.Count != count)
            throw new Exception($"'{Name}' expects {count} sub-items, got {Args.Length}");
    }

    public int IntArg(int index)
    {
        if (!int.TryParse(Args[index], out int value))
            throw new Exception($"'{Name}' argument {index + 1} must be an integer, got '{Args[index]}'");
        return value;
    }
}