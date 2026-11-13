namespace App.programs;

public static class ExamplePrograms
{
    private static readonly Random Random = new();

    private static readonly string[] Basic =
    [
        """
        Move 3
        Turn right
        Move 2
        Turn left
        Move 1
        """,
        """
        Turn right
        Move 4
        Turn left
        Turn left
        Move 2
        """
    ];

    private static readonly string[] Advanced =
    [
        """
        Move 2
        Repeat 4
            Move 3
            Turn right
        end
        """,
        """
        Turn right
        Repeat 3
            Move 1
            Turn left
            Move 1
            Turn right
        end
        Move 2
        """
    ];

    private static readonly string[] Expert =
    [
        """
        Repeat 3
            Repeat 2
                Move 2
                Turn right
            end
            Turn left
            Turn left
        end
        """,
        """
        Move 1
        Repeat 4
            Repeat 3
                Move 1
            end
            Turn right
        end
        """
    ];

    public static string RandomBasic() => Pick(Basic);
    public static string RandomAdvanced() => Pick(Advanced);
    public static string RandomExpert() => Pick(Expert);

    private static string Pick(string[] programs) => programs[Random.Next(programs.Length)];
}
