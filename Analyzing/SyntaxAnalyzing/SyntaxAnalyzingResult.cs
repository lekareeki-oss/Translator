using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class SyntaxAnalyzingResult
    {
        public SyntaxAnalyzingResult(bool isSuccessful, GramSymbol associatedSymbol)
        {
            IsSuccessful = isSuccessful;
            AssociatedSymbol = associatedSymbol;
        }

        public bool IsSuccessful { get; private set; }
        public GramSymbol AssociatedSymbol { get; private set; }
    }
}
