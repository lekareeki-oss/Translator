using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public static class GramRuleNumbers
    {
        public const int Identifier = 0;
        public const int Constant = 1;
        public const int Comparison= 2;
        public const int Assignment = 3;
        public const int IncompleteIf = 4;
        public const int CompleteIf = 5;
        public const int Program = 6;
    }
}
