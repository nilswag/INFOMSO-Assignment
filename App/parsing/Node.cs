namespace App.parsing;

public record Node(Type ProgramType, string Name, string[] Args, List<Node> Children)
{
    public static Node Leaf(Type programType, string name, params string[] args) => 
        new(programType, name, args, []);

    public static Node Branch(Type programType, string name, params Node[] children) =>
        new(programType, name, [], [.. children]);

    /// <summary>Validates the node argument count</summary>
    public void ExpectArgs(int count)
    {
        if (Args.Length != count)
            throw new Exception($"'{Name}' expects {count} argument(s), got {Args.Length}");
    }

    /// <summary>Validates the node child count</summary>
    public void ExpectChildren(int count)
    {
        if (Children.Count != count)
            throw new Exception($"'{Name}' expects {count} sub-items, got {Children.Count}");
    }

    /// <summary>Gets an integer argument and reports invalid values</summary>
    public int IntArg(int index)
    {
        if (!int.TryParse(Args[index], out int value))
            throw new Exception($"'{Name}' argument {index + 1} must be an integer, got '{Args[index]}'");
        return value;
    }
}