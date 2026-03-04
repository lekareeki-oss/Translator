namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class GramMatrixRowDefinition
    {
        public GramMatrixRowDefinition(GramSymbolType symbol, string relations)
        {
            Symbol = symbol;
            Relations = relations;
        }

        public GramSymbolType Symbol { get; private set; }
        public string Relations { get; private set; }
    }
}
