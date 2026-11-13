namespace App.parsing;

public interface IBuildable<T>
{
    static abstract T FromNode(Node node);
}