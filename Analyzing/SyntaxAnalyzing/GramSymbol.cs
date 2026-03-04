


using System.Collections.ObjectModel;

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class GramSymbol
    {
        public GramSymbol(GramSymbolType type, List<GramSymbol> included, int ruleNumber)
        {
            Type = type;
            Included = included;
            Value = "E";
            RuleNumber = ruleNumber;
        }

        public GramSymbol(GramSymbolType type)
        {
            Type = type;
            Included = new();
            Value = "";
        }

        public GramSymbol(GramSymbolType type, string value, int startPosition)
        {
            Type = type;
            Included = new();
            Value = value;
            StartPosition = startPosition;
        }

        public GramSymbolType Type { get; private set; }
        public List<GramSymbol> Included { get; private set; }

        public string Value { get; private set; }
        public int StartPosition { get; private set; }
        public int RuleNumber { get; private set; }

        public bool IsTerminal => Type != GramSymbolType.E;

        public override string ToString()
        {
            if (Included.Any())
            {
                return $"({string.Join(' ', Included.Select(x => x.ToString()))})";
            }

            return Value;
        }
    }
}
