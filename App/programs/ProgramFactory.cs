using App.commands;

namespace App.programs;

public static class ProgramFactory
{
    public static BasicProgram CreateBasic()
    {
        return new BasicProgram(new());
    }

    public static AdvancedProgram CreateAdvanced()
    {
        return new AdvancedProgram(new());
    }
    
    public static ExpertProgram CreateExpert()
    {
        return new ExpertProgram(new());
    }
}