using App.commands;

namespace App.parsing.io;

public interface IProgramIO
{
    List<Node> Read(string path);
    void Write(string path, List<Node> nodes);
}