namespace Core;

public class Parser
{
    private const int MaxSteps = 100_000;

    public ParserResult Parse(IReadOnlyList<Token> tokens)
    {
        var result = new ParserResult();
        var stack = new Stack<int>();
        int state = PdaTable.Start;
        int pos = 0;

        for (int n = 1; n <= MaxSteps; n++)
        {
            Token? cur = pos < tokens.Count ? tokens[pos] : null;
            int code = cur?.Code ?? PdaTable.Eof;
            int line = cur?.Line ?? (tokens.Count > 0 ? tokens[^1].Line : 1);
            string lexeme = cur?.Text ?? "EOF";
            string stackText = stack.Count == 0 ? "—" : string.Join(" ", stack.Reverse());
            var t = PdaTable.States[state].FirstOrDefault(x => x.Input == null || x.Input == code);
            if (t != null)
            {
                Fail(result, n, state, lexeme, stackText, $"Немає переходу зі стану {state}", line);
                return result;
            }

            switch (t.Action)
            {
                case PdaAction.Next:
                    result.Steps.Add(new ParseStep(n, state, lexeme, stackText, $"→ {t.NextState}"));
                    state = t.NextState;
                    pos++;
                    break;

                case PdaAction.Call:
                    result.Steps.Add(new ParseStep(n, state, lexeme, stackText,
                        $"п/а {SubName(t.NextState)}, у стек {t.ReturnState}"));
                    stack.Push(t.ReturnState);
                    state = t.NextState;
                    break;

                case PdaAction.Exit:
                    if (stack.Count == 0)
                    {
                        Fail(result, n, state, lexeme, stackText, "Вихід з підавтомата при порожньому стеку", line);
                        return result;
                    }
                    int ret = stack.Pop();
                    result.Steps.Add(new ParseStep(n, state, lexeme, stackText, $"вихід, зі стека {ret}"));
                    state = ret;
                    break;

                case PdaAction.Accept:
                    result.Steps.Add(new ParseStep(n, state, lexeme, stackText, "Розбір успішний"));
                    return result;

                case PdaAction.Error:
                    Fail(result, n, state, lexeme, stackText, t.Message, line);
                    return result;
            }
        }
        result.Errors.Add(new SyntaxError("Перевищено ліміт кроків МПА", 0));
        return result;
    }
    private static void Fail(ParserResult r, int n, int state, string lexeme, string stack, string msg, int line)
    {
        r.Steps.Add(new ParseStep(n, state, lexeme, stack, "ПОМИЛКА: " + msg));
        r.Errors.Add(new SyntaxError($"{msg} (отримано '{lexeme}')", line));
    }
    private static string SubName(int start) => start switch
    {
        PdaTable.OpStart => "<опер.>",
        PdaTable.ExprStart => "<вираз>",
        PdaTable.LogStart => "<лог.вираз>",
        _ => start.ToString()
    };
}