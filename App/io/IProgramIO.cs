using App.commands;

namespace App.io;

public interface IProgramIO
{
    public LinkedList<Command> Parse(string path);
    public void Export(LinkedList<Command> commands);
}