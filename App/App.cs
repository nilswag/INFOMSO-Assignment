using App.programs;

namespace App;

class App
{
    static void Main(string[] args)
    {
        var program = new ExpertProgram(new());
        program.LoadProgram("test.txt");
        Console.Out.WriteLine("Hello World!");
    }
}