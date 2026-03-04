using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer
{
    public enum TokenType
    {
        Identifier = 0,
        Integer = 1,
        Float = 2,
        KeyWordIf = 3,
        KeyWordElse = 4,
        KeyWordThen = 5,
        Assignment = 6,
        Separator = 7,
        ComparisonOperator = 8,
        Comment = 9
    }
}
