using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing
{
    public class Symbols
    {
        public const string Spaces = " \r\n\t";
        public const string Digits = "0123456789";
        public const string Letters = "abcdefghijklmnpqrstuvwxyz";
        public const string Letters_ = "abcdefghijklmnpqrstuvwxyz_";
        public const char Eof = '~';
        public const string Operators = "><=";
    }
}
