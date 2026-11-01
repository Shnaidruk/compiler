using Core;

namespace UI;

public partial class Form1 : Form
{
    
    private readonly Scanner _scanner = new();
    public Form1()
    {
        InitializeComponent();
        gridTokens.ReadOnly = true;
        gridIdn.ReadOnly = true;
        gridCon.ReadOnly = true;
    }

    private void btnLoad_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog{Filter = "Text|*.txt|All|*.*"};
        if (dlg.ShowDialog() == DialogResult.OK)
            txtSourse.Text = File.ReadAllText(dlg.FileName);
    }

    private void btnAnalyze_Click(object sender, EventArgs e)
    {
        ScannerResult result = _scanner.Analyze(txtSourse.Text);
        
        gridTokens.DataSource = result.Tokens.Select((t, i) => new
        {
            N = i + 1,
            Лексема = t.Text,
            Код = t.Code,
            Рядок = t.Line,
            Індекс = t.TableIndex
        }).ToList();
        
        gridIdn.DataSource = result.Identifiers
            .Select((name, i) => new { N = i + 1, Ідентифікатор = name })
            .ToList();

        gridCon.DataSource = result.Constants
            .Select((val, i) => new { N = i + 1, Константа = val })
            .ToList();
        
        lstErrors.Items.Clear();
        if (result.Errors.Count == 0)
            lstErrors.Items.Add("Код виконання 0");
        else
            foreach (var err in result.Errors)
                lstErrors.Items.Add($"Рядок {err.Line}: {err.Message}");
    }
}