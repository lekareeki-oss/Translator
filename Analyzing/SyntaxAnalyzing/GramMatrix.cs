using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class GramMatrix
    {
        private Dictionary<(GramSymbolType, GramSymbolType), char> _mapping = new();

        public GramMatrix(params GramMatrixRowDefinition[] definitions)
        {
            var syms = definitions.Select(x => x.Symbol).ToArray();

            for (int i = 0; i < definitions.Length; i++)
            {
                var sym = definitions[i].Symbol;
                var relations = definitions[i].Relations;

                for (int j = 0; j < relations.Length; j++)
                {
                    _mapping.Add((sym, syms[j]), relations[j]);
                }
            }
        }

        public char GetRelation(GramSymbolType symbol1, GramSymbolType symbol2)
        {
            return _mapping[(symbol1, symbol2)];
        }
    }
}
