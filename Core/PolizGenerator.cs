namespace Core;

public class PolizGenerator
{
    public static readonly Dictionary<string, int> Priorities = new()
    {
        ["("] = 0, ["if"] = 0, ["repeat"] = 0,
        [":="] = 1,
        ["<"] = 2, [">"] = 2, ["<="] = 2, [">="] = 2, ["=="] = 2, ["!="] = 2,
        ["+"] = 3, ["-"] = 3,
        ["*"] = 4, ["/"] = 4
    };
    
    private class StackEntry(string text, int line, string? label = null)
    {
        public string Text { get; } = text;
        public int Line { get; } = line;
        public string? Label { get; } = label; 
        public bool UntilSeen { get; set; }   
        public bool IsMarker => Text is "if" or "repeat";
        public override string ToString() => Label == null ? Text : $"{Text}({Label})";
    }
    
    private readonly List<StackEntry> _stack = new(); 
    private PolizResult _result = new();
    private int _labelCounter;
    private PolizKind? _ioMode; 
    
    public PolizResult Generate(IReadOnlyList<Token> tokens)
    {
        _stack.Clear();
        _result = new PolizResult();
        _labelCounter = 0;
        _ioMode = null;

        int begin = tokens.ToList().FindIndex(t => t.Code == LexTable.Keywords["begin"]);
        int n = 0;

        for (int i = begin + 1; i < tokens.Count; i++)
        {
            Token t = tokens[i];
            int before = _result.Items.Count;
            string lexeme = t.Text;

            if (t.Code == LexTable.Keywords["end."])
            {
                FlushStatement();
                AddStep(++n, lexeme, before);
                break;
            }

            switch (t.Text)
            {
                case "¶":
                    FlushStatement();
                    break;

                case "read":
                    _ioMode = PolizKind.Read;
                    break;
                case "write":
                    _ioMode = PolizKind.Write;
                    break;

                case "if":
                    _stack.Add(new StackEntry("if", t.Line, NewLabel()));
                    break;
                case "goto":
                    PopUntilMarker();
                    var ifEntry = _stack[^1];
                    Emit(PolizKind.Label, ifEntry.Label!, t.Line);
                    Emit(PolizKind.JumpFalse, "УПХ", t.Line);
                    break;

                case "repeat":
                {
                    var label = NewLabel();
                    Emit(PolizKind.LabelDef, label, t.Line);
                    _stack.Add(new StackEntry("repeat", t.Line, label));
                    break;
                }
                case "until":
                    PopUntilMarker();
                    _stack[^1].UntilSeen = true;
                    break;

                case "(":
                    if (_ioMode == null) _stack.Add(new StackEntry("(", t.Line));
                    break;
                case ")":
                    if (_ioMode != null) { _ioMode = null; break; }
                    while (_stack[^1].Text != "(") PopToOutput();
                    _stack.RemoveAt(_stack.Count - 1); 
                    break;
                case ",":
                    break; 

                default:
                    if (t.Code == LexTable.Id) HandleId(tokens, ref i);
                    else if (t.Code == LexTable.Const) Emit(PolizKind.Const, t.Text, t.Line);
                    else if (Priorities.TryGetValue(t.Text, out int prio)) HandleOperator(t, prio);
                    break;
            }

            AddStep(++n, lexeme, before);
        }

        return _result;
    }
    
    private void HandleId(IReadOnlyList<Token> tokens, ref int i)
    {
        Token t = tokens[i];
        Token? next = i + 1 < tokens.Count ? tokens[i + 1] : null;
        Token? prev = i > 0 ? tokens[i - 1] : null;

        if (next != null && next.Text == ":")
        {
            Emit(PolizKind.LabelDef, t.Text, t.Line);
            i++;
        }
        else if (prev != null && prev.Text == "goto")
        {
            Emit(PolizKind.Label, t.Text, t.Line);
            Emit(PolizKind.Jump, "БП", t.Line);
        }
        else if (_ioMode != null)
        {
            Emit(PolizKind.Variable, t.Text, t.Line);
            Emit(_ioMode.Value, _ioMode == PolizKind.Read ? "RD" : "WR", t.Line);
        }
        else
        {
            Emit(PolizKind.Variable, t.Text, t.Line);
        }
    }
    
    private void HandleOperator(Token t, int prio)
    {
        while (_stack.Count > 0 && Priorities[_stack[^1].Text] >= prio)
            PopToOutput();
        _stack.Add(new StackEntry(t.Text, t.Line));
    }
    
    private void FlushStatement()
    {
        PopUntilMarker();
        if (_stack.Count == 0) return;

        var top = _stack[^1];
        if (top.Text == "if")
        {
            Emit(PolizKind.LabelDef, top.Label!, top.Line);
            _stack.RemoveAt(_stack.Count - 1);
        }
        else if (top.Text == "repeat" && top.UntilSeen)
        {
            Emit(PolizKind.Label, top.Label!, top.Line);
            Emit(PolizKind.JumpFalse, "УПХ", top.Line);
            _stack.RemoveAt(_stack.Count - 1);
        }
    }
    
    private void PopUntilMarker()
    {
        while (_stack.Count > 0 && !_stack[^1].IsMarker)
            PopToOutput();
    }

    private void PopToOutput()
    {
        var e = _stack[^1];
        _stack.RemoveAt(_stack.Count - 1);
        if (e.Text != "(") Emit(PolizKind.Operator, e.Text, e.Line);
    }

    private void Emit(PolizKind kind, string text, int line) =>
        _result.Items.Add(new PolizItem(kind, text, line));

    private string NewLabel() => $"_m{++_labelCounter}";

    private void AddStep(int n, string lexeme, int before)
    {
        string added = string.Join(" ", _result.Items.Skip(before));
        string stack = _stack.Count == 0 ? "—" : string.Join(" ", _stack);
        _result.Steps.Add(new PolizStep(n, lexeme, stack, added, _result.ToString()));
    }
}