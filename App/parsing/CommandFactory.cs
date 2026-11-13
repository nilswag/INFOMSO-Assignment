using System.Runtime.CompilerServices;
using App.commands;

namespace App.parsing;

public static class CommandFactory
{
    private static Dictionary<string, Func<Node, Command>> _builders = [];

    public static void Register<T>(string name) where T : IBuildable<Command> => _builders[name] = T.FromNode;

    public static Command Build(Node node) => 
        _builders.TryGetValue(node.Name, out var build) 
        ? build(node) : throw new Exception($"Unknown command '{node.Name}'");

    public static LinkedList<Command> BuildAll(IEnumerable<Node> nodes)
    {
        var list = new LinkedList<Command>();
        foreach (var node in nodes)
            list.AddLast(Build(node));
            
        return list;
    }
}