using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer
{
    public class TokenInfo
    {
        public TokenType Type { get; private set; }
        public string TypeStr => Type.ToStr();
        public string Value { get; private set; }
        public int StartPosition { get; private set; }

        public TokenInfo(TokenType type, string value, int startPosition)
        {
            Type = type;
            Value = value;
            StartPosition = startPosition;
        }
    }
}
