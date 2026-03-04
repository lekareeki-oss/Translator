using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.Optimization
{
    public enum TriadType
    {
        If,
        Jmp,
        Less,
        Greater,
        Equals,
        Assign,
        Nop
    }
}
