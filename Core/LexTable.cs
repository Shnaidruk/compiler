namespace Core;

public class LexTable
{
   public const int Const = 3;
   public const int Id = 4;
   public const int EndOfLine = 14;
   
   public static readonly Dictionary<string, int> Keywords = new()
   {
      ["program"] = 1, ["var"] = 2, ["real"] = 5, ["begin"] = 6,
      ["end."] = 7, ["read"] = 8, ["write"] = 9, ["repeat"] = 10, 
      ["until"] = 11, ["if"] = 12, ["goto"] = 13
   };

   public static readonly Dictionary<string, int> Delimiters = new()
   {
      [":="] = 15, [">"] = 16, ["<"] = 17, [">="] = 18, ["<="] = 19,
      ["=="] = 20, ["!="] = 21, ["+"] = 22, ["-"] = 23, ["("] = 24,
      [")"] = 25, ["*"] = 26, ["/"] = 27, [","] = 28, ["^"] = 29
   };
}