using App.commands;
using App.programs;

namespace Tests
{
    public class GetMetricTests
    {
        [Fact]
        public void MetricsIncludeNestedCommandsAndRepeats()
        {
            ExpertProgram program = ProgramFactory.CreateExpert();
            Repeat outer = new(2);
            Repeat inner = new(3);
            inner.AddChild(new Move(1), typeof(ExpertProgram));
            outer.AddChild(inner, typeof(ExpertProgram));
            program.AddCommand(outer);

            ProgramMetrics metrics = program.GetMetrics();

            Assert.Equal(3, metrics.NrCommands);
            Assert.Equal(2, metrics.MaxNesting);
            Assert.Equal(2, metrics.NrRepeats);
        }
    }
}
