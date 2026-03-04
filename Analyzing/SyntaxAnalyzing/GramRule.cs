

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class GramRule
    {
        private GramSymbolType[] _symbols;

        public int Number { get; private set; }

        public GramRule(int number, IEnumerable<GramSymbolType> symbols)
        {
            _symbols = symbols.ToArray();
            Number = number;
        }

        public bool IsMatching(IEnumerable<GramSymbolType> symbols)
        {
            var symbolsToProcess = symbols.ToArray();

            if (symbolsToProcess.Length != _symbols.Length)
            {
                return false;
            }

            for (int i = 0; i < _symbols.Length; i++)
            {
                if (_symbols[i] != symbolsToProcess[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
