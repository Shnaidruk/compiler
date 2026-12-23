namespace Core;

public enum PdaAction
{
    Next,
    Call,
    Exit,
    Accept,
    Error
}

public record PdaTransition(int? Input, PdaAction Action, int NextState=0, int ReturnState=0, string Message="");

public static class PdaTable
{
    public const int Eof = 0;
    public const int Start = 1;
    public const int OpStart = 20;
    public const int ExprStart = 40;
    public const int LogStart = 50;

    private static int K(string s) => LexTable.Keywords[s];
    private static int D(string s) => LexTable.Delimiters[s];
    private const int Id = LexTable.Id;
    private const int Con = LexTable.Const;
    private const int Eol = LexTable.EndOfLine;
    
    private static PdaTransition Go(int input, int next) => new(input, PdaAction.Next, next);
    private static PdaTransition Call(int sub, int ret) => new(null, PdaAction.Call, sub, ret);
    private static PdaTransition Exit() => new(null, PdaAction.Exit);
    private static PdaTransition Err(string msg) => new(null, PdaAction.Error, Message: msg);
    private static PdaTransition ErrOn(int input, string msg) => new(input, PdaAction.Error, Message: msg);

    public static readonly Dictionary<int, PdaTransition[]> States = new()
    {
        // ---------- <програма> ----------
        [1] = [Go(K("program"), 2), Err("Програма повинна починатися з 'program'")],
        [2] = [Go(Id, 3), Err("Очікується назва програми")],
        [3] = [Go(Eol, 4), Err("Очікується кінець рядка після назви програми")],
        [4] = [Go(K("var"), 5), Err("Очікується 'var'")],
        [5] = [Go(Id, 6), Err("Очікується ідентифікатор у списку оголошень")],
        [6] = [Go(D(","), 5), Go(D(":"), 7), Err("Очікується ',' або ':'")],
        [7] = [Go(K("real"), 8), Err("Очікується тип 'real'")],
        [8] = [Go(Eol, 9), Err("Очікується кінець рядка після оголошення змінних")],
        [9] = [Go(K("begin"), 10), Err("Очікується 'begin'")],
        [10] = [Go(Eol, 11), Err("Очікується кінець рядка після 'begin'")],
        [11] = [Call(OpStart, 12)],
        [12] = [Go(Eol, 13), Err("Очікується кінець рядка після оператора")],
        [13] = [Go(K("end."), 14), ErrOn(Eof, "Очікується 'end.'"), Call(OpStart, 12)],
        [14] = [Go(Eol, 14), new(Eof, PdaAction.Accept), Err("Зайві лексеми після 'end.'")],
        // ---------- <опер.> ----------
        [20] =
        [
            Go(Id, 21), Go(K("read"), 24), Go(K("write"), 24),
            Go(K("repeat"), 28), Go(K("if"), 32), Err("Очікується оператор")
        ],
        [21] = [Go(D(":="), 22), Go(D(":"), 20), Err("Очікується ':=' або ':' після ідентифікатора")],
        [22] = [Call(ExprStart, 23)],
        [23] = [Exit()],
        [24] = [Go(D("("), 25), Err("Очікується '('")],
        [25] = [Go(Id, 26), Err("Очікується ідентифікатор")],
        [26] = [Go(D(","), 25), Go(D(")"), 23), Err("Очікується ',' або ')'")],
        // repeat ¶ <сп.оп.> ¶ until <лог.вираз>
        [28] = [Go(Eol, 29), Err("Очікується кінець рядка після 'repeat'")],
        [29] = [Call(OpStart, 30)],
        [30] = [Go(Eol, 31), Err("Очікується кінець рядка після оператора в тілі repeat")],
        [31] =
        [
            Go(K("until"), 33), ErrOn(K("end."), "Очікується 'until'"),
            ErrOn(Eof, "Очікується 'until'"), Call(OpStart, 30)
        ],
        [33] = [Call(LogStart, 23)],
        // if <лог.вираз> goto <мітка>
        [32] = [Call(LogStart, 34)],
        [34] = [Go(K("goto"), 35), Err("Очікується 'goto'")],
        [35] = [Go(Id, 23), Err("Очікується мітка після 'goto'")],

        // ---------- <вираз> ----------
        [40] = [Go(Id, 41), Go(Con, 41), Go(D("("), 42), Err("Очікується ідентифікатор, константа або '('")],
        [41] = [Go(D("+"), 40), Go(D("-"), 40), Go(D("*"), 40), Go(D("/"), 40), Exit()],
        [42] = [Call(ExprStart, 43)],
        [43] = [Go(D(")"), 41), Err("Очікується ')'")],

        // ---------- <лог.вираз> ----------
        [50] = [Call(ExprStart, 51)],
        [51] =
        [
            Go(D("<"), 52), Go(D(">"), 52), Go(D("<="), 52), Go(D(">="), 52),
            Go(D("=="), 52), Go(D("!="), 52), Err("Очікується знак відношення")
        ],
        [52] = [Call(ExprStart, 53)],
        [53] = [Exit()]
    };

}