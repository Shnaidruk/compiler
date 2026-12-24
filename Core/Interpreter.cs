using System.Globalization;

namespace Core;

public class Interpreter
{
    private const int MaxSteps = 100_000;
    
    private record Operand(PolizKind Kind, string Text, double Value = 0)
    {
        public override string ToString() => Kind == PolizKind.Const
            ? Value.ToString(CultureInfo.InvariantCulture)
            : Text;
    }
    
    private class RuntimeException(string message, int line) : Exception(message)
    {
        public int Line { get; } = line;
    }
    
    public InterpreterResult Run(IReadOnlyList<PolizItem> poliz, Func<string, double?> input)
    {
        var result = new InterpreterResult();
        var stack = new Stack<Operand>();
        
        var labels = new Dictionary<string, int>();
        for (int k = 0; k < poliz.Count; k++)
            if (poliz[k].Kind == PolizKind.LabelDef)
                labels[poliz[k].Text] = k;

        int ip = 0;
        int n = 0;
        try
        {
            while (ip < poliz.Count)
            {
                if (++n > MaxSteps)
                    throw new RuntimeException("Перевищено ліміт кроків (можливо, нескінченний цикл)", poliz[ip].Line);

                PolizItem item = poliz[ip];
                int next = ip + 1;
                string comment;

                switch (item.Kind)
                {
                    case PolizKind.Variable:
                        stack.Push(new Operand(PolizKind.Variable, item.Text));
                        comment = $"Занести змінну {item.Text}";
                        break;

                    case PolizKind.Const:
                        double c = double.Parse(item.Text, CultureInfo.InvariantCulture);
                        stack.Push(new Operand(PolizKind.Const, item.Text, c));
                        comment = $"Занести константу {item.Text}";
                        break;

                    case PolizKind.Label:
                        stack.Push(new Operand(PolizKind.Label, item.Text));
                        comment = $"Занести мітку {item.Text}";
                        break;

                    case PolizKind.LabelDef:
                        comment = $"Мітка {item.Text}:";
                        break;

                    case PolizKind.Operator when item.Text == ":=":
                    {
                        double v = ValueOf(Pop(stack, item), result, item);
                        Operand target = Pop(stack, item);
                        if (target.Kind != PolizKind.Variable)
                            throw new RuntimeException("Ліворуч від ':=' має бути змінна", item.Line);
                        result.Variables[target.Text] = v;
                        comment = $"{target.Text} := {Fmt(v)}";
                        break;
                    }

                    case PolizKind.Operator:
                    {
                        double b = ValueOf(Pop(stack, item), result, item);
                        double a = ValueOf(Pop(stack, item), result, item);
                        double r = Compute(item, a, b);
                        stack.Push(new Operand(PolizKind.Const, Fmt(r), r));
                        comment = $"{Fmt(a)} {item.Text} {Fmt(b)} = {Fmt(r)}";
                        break;
                    }

                    case PolizKind.Read:
                    {
                        Operand target = Pop(stack, item);
                        double? v = input(target.Text);
                        if (v == null)
                            throw new RuntimeException($"Введення змінної '{target.Text}' скасовано", item.Line);
                        result.Variables[target.Text] = v.Value;
                        comment = $"Введено {target.Text} = {Fmt(v.Value)}";
                        break;
                    }

                    case PolizKind.Write:
                    {
                        Operand op = Pop(stack, item);
                        double v = ValueOf(op, result, item);
                        result.Output.Add($"{op.Text} = {Fmt(v)}");
                        comment = $"Виведено {op.Text} = {Fmt(v)}";
                        break;
                    }

                    case PolizKind.Jump:
                    {
                        string label = Pop(stack, item).Text;
                        next = Target(labels, label, item);
                        comment = $"БП на {label}";
                        break;
                    }

                    case PolizKind.JumpFalse:
                    {
                        string label = Pop(stack, item).Text;
                        double cond = ValueOf(Pop(stack, item), result, item);
                        if (cond == 0)
                        {
                            next = Target(labels, label, item);
                            comment = $"УПХ: умова хибна, перехід на {label}";
                        }
                        else comment = "УПХ: умова істинна, переходу немає";
                        break;
                    }

                    default:
                        throw new RuntimeException($"Невідомий елемент ПОЛІЗ '{item.Text}'", item.Line);
                }

                ip = next;
                result.Steps.Add(new ExecStep(n, StackText(stack), RestText(poliz, ip), comment));
            }
        }
        catch (RuntimeException ex)
        {
            result.Errors.Add(new RuntimeError(ex.Message, ex.Line));
            result.Steps.Add(new ExecStep(n, StackText(stack), RestText(poliz, ip), "ПОМИЛКА: " + ex.Message));
        }

        return result;
    }

    private static Operand Pop(Stack<Operand> stack, PolizItem item)
    {
        if (stack.Count == 0)
            throw new RuntimeException($"Стек операндів порожній при виконанні '{item.Text}'", item.Line);
        return stack.Pop();
    }

    private static double ValueOf(Operand op, InterpreterResult r, PolizItem item)
    {
        switch (op.Kind)
        {
            case PolizKind.Const:
                return op.Value;
            case PolizKind.Variable:
                if (r.Variables.TryGetValue(op.Text, out double v)) return v;
                throw new RuntimeException($"Змінна '{op.Text}' використовується без значення", item.Line);
            default:
                throw new RuntimeException($"'{op.Text}' не є числовим операндом", item.Line);
        }
    }

    private static double Compute(PolizItem item, double a, double b) => item.Text switch
    {
        "+" => a + b,
        "-" => a - b,
        "*" => a * b,
        "/" => b == 0 ? throw new RuntimeException("Ділення на нуль", item.Line) : a / b,
        "<" => a < b ? 1 : 0,
        ">" => a > b ? 1 : 0,
        "<=" => a <= b ? 1 : 0,
        ">=" => a >= b ? 1 : 0,
        "==" => a == b ? 1 : 0,
        "!=" => a != b ? 1 : 0,
        _ => throw new RuntimeException($"Невідома операція '{item.Text}'", item.Line)
    };

    private static int Target(Dictionary<string, int> labels, string label, PolizItem item) =>
        labels.TryGetValue(label, out int pos)
            ? pos
            : throw new RuntimeException($"Мітку '{label}' не знайдено", item.Line);

    private static string Fmt(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);

    private static string StackText(Stack<Operand> s) =>
        s.Count == 0 ? "—" : string.Join(" ", s.Reverse());

    private static string RestText(IReadOnlyList<PolizItem> p, int from) =>
        from >= p.Count ? "—" : string.Join(" ", p.Skip(from));

}