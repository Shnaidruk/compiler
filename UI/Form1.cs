using Core;

namespace UI;

public partial class Form1 : Form
{
    
    private readonly Scanner _scanner = new();
    private readonly Parser _parser = new();
    private readonly PolizGenerator _polizGenerator = new();
    
    private ScannerResult? _scanResult;
    private ParserResult? _parseResult;
    private PolizResult? _polizResult;
    
    private const string LexPrefix = "Лексичний аналіз: ";
    private const string SyntaxPrefix = "Синтаксичний аналіз: ";
    private const string PolizPrefix = "ПОЛІЗ: ";
    
    public Form1()
    {
        InitializeComponent();
        gridTokens.ReadOnly = true;
        gridIdn.ReadOnly = true;
        gridCon.ReadOnly = true;
        
        txtSourse.TextChanged += (_, _) => ResetScanner();
    }

    private void btnLoad_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog{Filter = "Text|*.txt|All|*.*"};
        if (dlg.ShowDialog() == DialogResult.OK)
            txtSourse.Text = File.ReadAllText(dlg.FileName);
    }
    
    private void btnAnalyze_Click(object sender, EventArgs e) => RunScanner();
    private void btnParse_Click(object sender, EventArgs e) => RunParser();
    private void btnPoliz_Click(object sender, EventArgs e) => RunPoliz();
    
    private void btnRunAll_Click(object sender, EventArgs e)
    {
        _ = RunScanner() && RunParser() && RunPoliz();
    }
    
    private bool RunScanner()
    {
        _scanResult = _scanner.Analyze(txtSourse.Text);
        
        gridTokens.DataSource = _scanResult.Tokens.Select((t, i) => new
        {
            N = i + 1,
            Лексема = t.Text,
            Код = t.Code,
            Рядок = t.Line,
            Індекс = t.TableIndex
        }).ToList();
        
        gridIdn.DataSource = _scanResult.Identifiers
            .Select((name, i) => new { N = i + 1, Ідентифікатор = name })
            .ToList();

        gridCon.DataSource = _scanResult.Constants
            .Select((val, i) => new { N = i + 1, Константа = val })
            .ToList();
        
        lstErrors.Items.Clear();
        if (_scanResult.Errors.Count == 0)
            AddMessage(LexPrefix, "код виконання 0");
        else
            foreach (var err in _scanResult.Errors)
                AddMessage(LexPrefix, $"рядок {err.Line}: {err.Message}");
        
        return _scanResult.Errors.Count == 0;
    }

    private bool RunParser()
    {
        if (_scanResult == null || _scanResult.Errors.Count > 0)
        {
            MessageBox.Show("Спочатку виконайте лексичний аналіз без помилок.");
            return false;
        }

        ResetParser();
        _parseResult = _parser.Parse(_scanResult.Tokens);

        gridParse.DataSource = _parseResult.Steps.Select(s => new
        {
            N = s.N,
            Стан = s.State,
            Лексема = s.Lexeme,
            Стек = s.Stack,
            Дія = s.Action
        }).ToList();

        if (_parseResult.Success)
            AddMessage(SyntaxPrefix, "розбір успішний");
        else
            foreach (var err in _parseResult.Errors)
                AddMessage(SyntaxPrefix, $"рядок {err.Line}: {err.Message}");

        return _parseResult.Success;
    }

    private bool RunPoliz()
    {
        if (_scanResult == null || _parseResult == null || !_parseResult.Success)
        {
            MessageBox.Show("Спочатку виконайте синтаксичний аналіз без помилок.");
            return false;
        }
        ResetPoliz();
        _polizResult = _polizGenerator.Generate(_scanResult.Tokens);
        
        txtPoliz.Text = _polizResult.ToString();
        gridPoliz.DataSource = _polizResult.Steps.Select(s => new
        {
            N = s.N,
            Лексема = s.Lexeme,
            Стек_операторів = s.Stack,
            Додано = s.Added,
            ПОЛІЗ = s.Poliz
        }).ToList();

        AddMessage(PolizPrefix, $"побудовано, {_polizResult.Items.Count} елементів");
        return true;
    }
    
    private void AddMessage(string prefix, string text)
    {
        lstErrors.Items.Add(prefix + text);
        lstErrors.TopIndex = lstErrors.Items.Count - 1; // прокрутити до останнього
    }
    
    private void RemoveMessages(string prefix)
    {
        for (int i = lstErrors.Items.Count - 1; i >= 0; i--)
            if (lstErrors.Items[i] is string s && s.StartsWith(prefix))
                lstErrors.Items.RemoveAt(i);
    }
    
    private void ResetScanner()
    {
        _scanResult = null;
        gridTokens.DataSource = null;
        gridIdn.DataSource = null;
        gridCon.DataSource = null;
        RemoveMessages(LexPrefix);
        ResetParser();
    }

    private void ResetParser()
    {
        _parseResult = null;
        gridParse.DataSource = null;
        RemoveMessages(SyntaxPrefix);
    }
    
    private void ResetPoliz()
    {
        _polizResult = null;
        txtPoliz.Clear();
        gridPoliz.DataSource = null;
        RemoveMessages(PolizPrefix);
    }
    
}