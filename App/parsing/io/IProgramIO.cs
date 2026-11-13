using App.commands;

namespace App.parsing.io;

public interface IProgramIO
{
    List<Node> Read(Type programType, string path);
    void Write(Type programType, string path, List<Node> nodes);
}