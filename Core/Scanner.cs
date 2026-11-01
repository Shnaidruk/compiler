namespace Core;

public class Scanner
{
    private string _text = "";
    private int _pos;
    private int _line;
    private ScannerResult _result = new();

    private const char Eof = '\0';
    
    private enum Section { Header, Declarations, Body }

    private Section _section;
    private readonly HashSet<string> _declared = new();
    private readonly HashSet<string> _labels = new();
    private readonly List<(string Name, int Line)> _gotoUses = new();

    public ScannerResult Analyze(string text)
    {
        _text = text;
        _pos = 0;
        _line = 1;
        _result = new ScannerResult();
        
        _section = Section.Header;
        _declared.Clear();
        _labels.Clear();
        _gotoUses.Clear();

        char c;
        string s;

    l1: 
        c = NextChar();
        if (c == Eof) goto lEnd;
        if (c == ' ' || c == '\t' || c == '\r') goto l1;
        if (c == '\n')
        {
            AddEndOfLine();
            _line++;
            goto l1;
        }

        s = c.ToString();
        switch (c)
        {
            case >= 'a' and <= 'z': goto l2;
            case >= '0' and <= '9': goto l3;
            case '.': goto l5;
            case ':':
            case '<':
            case '>': goto l6;
            case '=': goto l7;
            case '!': goto l8;
            case '+': case '-': case '*': case '/':
            case '(': case ')': case ',':
                AddDelimiter(s);
                goto l1;
            default:
                Error($"Недопустимий символ '{c}'");
                goto l1;
        }

    l2: 
        c = NextChar();
        if (IsLetter(c) || IsDigit(c)) { s += c; goto l2; }
        if (s == "end" && c == '.') { AddKeyword("end."); goto l1; }
        RetPos(c);
        AddWord(s);
        goto l1;

    l3: 
        c = NextChar();
        if (IsDigit(c)) { s += c; goto l3; }
        if (c == '.') { s += c; goto l4; }
        RetPos(c);
        AddConstant(s);
        goto l1;

    l4: 
        c = NextChar();
        if (IsDigit(c)) { s += c; goto l4; }
        RetPos(c);
        AddConstant(s);
        goto l1;

    l5: 
        c = NextChar();
        if (IsDigit(c)) { s += c; goto l4; }
        RetPos(c);
        Error("Після '.' очікується цифра");
        goto l1;

    l6: 
        c = NextChar();
        if (c == '=') AddDelimiter(s + c);
        else { RetPos(c); AddDelimiter(s); }
        goto l1;

    l7: 
        c = NextChar();
        if (c == '=') AddDelimiter("==");
        else { RetPos(c); Error("Очікується '==' (одинарне '=' недопустиме)"); }
        goto l1;

    l8: 
        c = NextChar();
        if (c == '=') AddDelimiter("!=");
        else { RetPos(c); Error("Очікується '!=' (самотній '!' недопустимий)"); }
        goto l1;

    lEnd:
        CheckGotoLabels();
        return _result;
    }

    
    private char NextChar() => _pos < _text.Length ? _text[_pos++] : Eof;
    private void RetPos(char c) { if (c != Eof) _pos--; }

    
    private static bool IsLetter(char c) => c >= 'a' && c <= 'z';
    private static bool IsDigit(char c) => c >= '0' && c <= '9';

    
    private void AddEndOfLine()
    {
        var last = _result.Tokens.LastOrDefault();
        if (last == null || last.Code == LexTable.EndOfLine) return;
        _result.Tokens.Add(new Token("¶", LexTable.EndOfLine, _line, null));
    }

    private void AddKeyword(string s) =>
        _result.Tokens.Add(new Token(s, LexTable.Keywords[s], _line, null));

    private void AddDelimiter(string s) =>
        _result.Tokens.Add(new Token(s, LexTable.Delimiters[s], _line, null));

    private void AddWord(string s)
    {
        if (LexTable.Keywords.TryGetValue(s, out int code))
        {
            if (s == "var")
                _section = Section.Declarations;
            else if (s == "begin") _section = Section.Body;
            _result.Tokens.Add(new Token(s, code, _line, null));
            return;
        }
            
        
        int idx = _result.AddUnique(_result.Identifiers, s);
        _result.Tokens.Add(new Token(s, LexTable.Id, _line, idx));

        var prev = _result.Tokens.Count >= 2
            ? _result.Tokens[^2] : null;
        
        if (prev != null && prev.Code == LexTable.Keywords["program"])
            return;
        
        if (_section == Section.Declarations)
        {
            if (!_declared.Add(s))
                Error($"Повторне оголошення змінної '{s}'");
            return;
        }
        
        if (_section == Section.Body)
        {
            if (prev != null && prev.Code == LexTable.Keywords["goto"])
            {
                _gotoUses.Add((s, _line));
                return;
            }
            
            if (IsAim())
            {
                if (!_labels.Add(s))
                    Error($"Мітку '{s}' уже визначено");
                return;
            }
            
            if (!_declared.Contains(s))
                Error($"Використання неоголошеного ідентифікатора '{s}'");
        }
    }

    private void AddConstant(string s)
    {
        int idx = _result.AddUnique(_result.Constants, s);
        _result.Tokens.Add(new Token(s, LexTable.Const, _line, idx));
    }

    private void Error(string message) =>
        _result.Errors.Add(new LexicalError(message, _line));
    
    private bool IsAim()
    {
        int p = _pos;
        while (p < _text.Length && (_text[p] == ' ' || _text[p] == '\t' || _text[p] == '\r'))
            p++;

        return p < _text.Length
               && _text[p] == ':'
               && !(p + 1 < _text.Length && _text[p + 1] == '=');
    }
    
    private void CheckGotoLabels()
    {
        foreach (var (name, line) in _gotoUses)
            if (!_labels.Contains(name))
                _result.Errors.Add(new LexicalError($"Мітку '{name}' не визначено", line));
    }
}