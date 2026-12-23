namespace App.parsing;

public class NodeFactory<T>(string type)
{
    private readonly Dictionary<string, Func<Node, T>> _builders = [];

    public Func<Node, T> this[string name]
    {
        set => _builders[name] = value;
    }

    // Resolve a registered builder or report an unknown node
    public T Build(Node node) => 
        _builders.TryGetValue(node.Name, out var build) 
            ? build(node)
            : throw new Exception($"Unknown {type} '{node.Name}'");

    public List<T> BuildAll(IEnumerable<Node> nodes) =>
        [.. nodes.Select(Build)];
}