namespace Core;

public record RuntimeError(string Message, int Line);

public record ExecStep(int N, string Stack, string Rest, string Comment);

public class InterpreterResult
{
    public List<ExecStep> Steps { get; } = new();
    public List<string> Output { get; } = new();
    public Dictionary<string, double> Variables { get; } = new();
    public List<RuntimeError> Errors { get; } = new();
    public bool Success => Errors.Count == 0;
}