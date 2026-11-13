using App;
using App.commands;
using App.game;
using App.programs;

namespace Tests;

//tests for the 3 example programs, checks if the end state is the same as in the assignment
public class ProgramFactoryTests
{
    [Fact]
    public void BasicProgramFactoryCreatesRunnableProgram()
    {
        BasicProgram program = ProgramFactory.CreateBasic();
        program.AddCommand(new Move(3));
        program.AddCommand(new Turn(Direction.Right));

        program.Run();

        Player p = program.GameState.Player;
        Assert.Equal((3, 0, Facing.South), (p.X, p.Y, p.Facing));
    }

    [Fact]
    public void AdvancedProgramFactoryCreatesRunnableProgram()
    {
        AdvancedProgram program = ProgramFactory.CreateAdvanced();
        Repeat repeat = new(2);
        repeat.AddChild(new Move(1), typeof(AdvancedProgram));
        program.AddCommand(repeat);

        program.Run();

        Player p = program.GameState.Player;
        Assert.Equal((2, 0, Facing.East), (p.X, p.Y, p.Facing));
    }

    [Fact]
    public void ExpertProgramFactoryCreatesRunnableProgram()
    {
        ExpertProgram program = ProgramFactory.CreateExpert();
        Repeat outer = new(1);
        Repeat inner = new(2);
        inner.AddChild(new Move(1), typeof(ExpertProgram));
        outer.AddChild(inner, typeof(ExpertProgram));
        program.AddCommand(outer);

        program.Run();

        Player p = program.GameState.Player;
        Assert.Equal((2, 0, Facing.East), (p.X, p.Y, p.Facing));
    }
}
