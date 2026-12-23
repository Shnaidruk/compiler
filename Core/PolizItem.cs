namespace Core;

public enum PolizKind
{
    Variable,  
    Const,     
    Operator,  
    Label,     
    LabelDef,  
    Jump,      
    JumpFalse, 
    Read,      
    Write      
}

public record PolizItem(PolizKind Kind, string Text, int Line)
{
    public override string ToString() => Kind == PolizKind.LabelDef ? Text + ":" : Text;
}