using System.Runtime.CompilerServices;
using App.commands;

namespace App.parsing;

public static class CommandFactory
{
    private static readonly NodeFactory<Command> _factory = new("command")
    {
        ["move"] = Move.FromNode,
        ["turn"] = Turn.FromNode,
        ["repeat"] = Repeat.FromNode,
        ["repeatuntil"] = RepeatUntil.FromNode,
        ["if"] = If.FromNode
    };

    public static Command Build(Node node) => _factory.Build(node);

    public static LinkedList<Command> BuildAll(IEnumerable<Node> nodes)
    {
        var list = new LinkedList<Command>();
        foreach (var node in nodes)
            list.AddLast(Build(node));
            
        return list;
    }
}