using App.commands;

namespace App.programs;

public static class ProgramFactory
{
    public static BasicProgram CreateBasic()
    {
        return new BasicProgram();
    }

    public static AdvancedProgram CreateAdvanced()
    {
        return new AdvancedProgram();
    }
    
    public static ExpertProgram CreateExpert()
    {
        return new ExpertProgram();
    }
}