using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public enum GramSymbolType
    {
        E = -1,
        If = 0,
        Else = 1,
        Then = 2,
        Id = 3,
        Float = 4,
        Separator = 5,
        Operator = 6,
        Assignment = 7,
        Initial = 8,
        Final = 9,
        Undefined
    }
}
