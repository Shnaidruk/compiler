namespace Core;

public record ParseStep(int N, int State, string Lexeme, string Stack, string Action);

public class ParserResult
{
    public List<ParseStep> Steps { get; } = new();
    public List<SyntaxError> Errors { get; } = new();
    public bool Success => Errors.Count == 0;
}