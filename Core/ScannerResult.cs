namespace Core;

public class ScannerResult
{
    public List<Token> Tokens { get; } = new();          
    public List<string> Identifiers { get; } = new();    
    public List<string> Constants { get; } = new();     
    public List<LexicalError> Errors { get; } = new();  
    
    public int AddUnique(List<string> table, string value)
    {
        int index = table.IndexOf(value);
        if (index < 0)
        {
            table.Add(value);
            index = table.Count - 1;
        }
        return index + 1;
    }
}