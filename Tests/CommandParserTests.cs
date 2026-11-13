using App.commands;
using App.parsing;
using App.parsing.io;
using App.programs;

namespace Tests;

public class CommandParserTests
{
    [Fact]
    public void ParseSimpleCommands()
    {
        string path = WriteProgram("Move 5\nTurn left\nTurn right");
        try
        {
            TextFileParser parser = new TextFileParser();

            var commands = CommandFactory.BuildAll(parser.Read(typeof(BasicProgram), path));

            string[] expected = { "Move 5", "Turn left", "Turn right" };
            Assert.Equal(expected, commands.Select(c => c.ToString()));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ParseRepeatWithIndentedBody()
    {
        string path = WriteProgram("Repeat 4\n    Move 10\n    Turn right\nend");
        try
        {
            TextFileParser parser = new TextFileParser();

            var commands = CommandFactory.BuildAll(parser.Read(typeof(AdvancedProgram), path));

            Repeat repeat = Assert.IsType<Repeat>(Assert.Single(commands));
            Assert.Equal(2, repeat.Body.Count);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string WriteProgram(string contents)
    {
        string path = Path.GetTempFileName();
        File.WriteAllText(path, contents);
        return path;
    }
}
