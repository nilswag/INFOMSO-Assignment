using App.commands.conditions;

namespace App.parsing;

public static class ConditionParser
{
    /// <summary>Parses condition text into a token based syntax tree</summary>
    public static Node Parse(string condition)
    {
        if (string.IsNullOrWhiteSpace(condition))
            throw new Exception("Condition cannot be empty");

        return Parse(condition.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    /// <summary>Builds the syntax tree with NOT then AND then OR precedence</summary>
    public static Node Parse(string[] tokens)
    {
        if (tokens.Length == 0)
            throw new Exception("Condition cannot be empty");

        var index = 0;
        var node = ParseOr(tokens, ref index);

        if (index != tokens.Length)
            throw new Exception($"Unexpected token '{tokens[index]}' in condition");

        return node;
    }

    public static Condition ParseCondition(string condition) =>
        ConditionFactory.Build(Parse(condition));

    public static Condition ParseCondition(string[] tokens) =>
        ConditionFactory.Build(Parse(tokens));

    private static Node ParseOr(string[] tokens, ref int index)
    {
        // OR is lowest precedence
        var left = ParseAnd(tokens, ref index);

        while (index < tokens.Length && tokens[index].Equals("or", StringComparison.OrdinalIgnoreCase))
        {
            index++;
            var right = ParseAnd(tokens, ref index);
            left = Node.Branch(typeof(Condition), "or", left, right);
        }

        return left;
    }

    private static Node ParseAnd(string[] tokens, ref int index)
    {
        // AND binds before OR
        var left = ParseNot(tokens, ref index);

        while (index < tokens.Length && tokens[index].Equals("and", StringComparison.OrdinalIgnoreCase))
        {
            index++;
            var right = ParseNot(tokens, ref index);
            left = Node.Branch(typeof(Condition), "and", left, right);
        }

        return left;
    }

    private static Node ParseNot(string[] tokens, ref int index)
    {
        // NOT consumes one condition
        if (index < tokens.Length && tokens[index].Equals("not", StringComparison.OrdinalIgnoreCase))
        {
            index++;
            var child = ParseAtom(tokens, ref index);
            return Node.Branch(typeof(Condition), "not", child);
        }

        return ParseAtom(tokens, ref index);
    }

    private static Node ParseAtom(string[] tokens, ref int index)
    {
        if (index >= tokens.Length)
            throw new Exception("Unexpected end of condition");

        var token = tokens[index++];

        if (token.Equals("(", StringComparison.Ordinal))
        {
            // Parse parentheses recursively
            var node = ParseOr(tokens, ref index);

            if (index >= tokens.Length || !tokens[index].Equals(")", StringComparison.Ordinal))
                throw new Exception("Missing closing parenthesis in condition");

            index++;
            return node;
        }

        if (token.Equals("obstacleahead", StringComparison.OrdinalIgnoreCase))
            return Node.Leaf(typeof(Condition), "obstacleahead");

        if (token.Equals("isfacing", StringComparison.OrdinalIgnoreCase))
            return Node.Leaf(typeof(Condition), "isfacing");

        throw new Exception($"Unexpected token '{token}' in condition");
    }
}