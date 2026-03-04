using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing
{
    public class AnalyzingResult
    {
        public AnalyzingResult(LexicalAnalyzingResult lexicalResult, SyntaxAnalyzingResult syntaxResult)
        {
            LexicalResult = lexicalResult;
            SyntaxResult = syntaxResult;
        }

        public LexicalAnalyzingResult LexicalResult { get; private set; }
        public SyntaxAnalyzingResult SyntaxResult { get; private set; }
    }
}
