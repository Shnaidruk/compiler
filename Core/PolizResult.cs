namespace Core;

public record PolizStep(int N, string Lexeme, string Stack, string Added, string Poliz);

public class PolizResult
{
    public List<PolizItem> Items { get; } = new();
    public List<PolizStep> Steps { get; } = new();

    public override string ToString() => string.Join(" ", Items);
}