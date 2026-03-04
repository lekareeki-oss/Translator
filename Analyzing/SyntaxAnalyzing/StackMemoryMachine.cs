

namespace LexicalAnalyzer.Analyzing.SyntaxAnalyzing
{
    public class StackMemoryMachine
    {
        private GramMatrix _gramMatrix;
        private GramRule[] _gramRules;

        private List<GramSymbol> _memory = new();

        public StackMemoryMachine(GramMatrix gramMatrix, IEnumerable<GramRule> gramRules)
        {
            _gramMatrix = gramMatrix;
            _gramRules = gramRules.ToArray();
        }

        public SyntaxAnalyzingResult Process(IEnumerable<GramSymbol> symbols)
        {
            var isSuccessful = true;
            var symbolsToProcess = symbols.Append(new GramSymbol(GramSymbolType.Final)).ToArray();
            var i = 0;

            ClearMemory();
            Push(new GramSymbol(GramSymbolType.Initial));
            
            while (true)
            {
                var sym = symbolsToProcess[i];
                var topTerminal = PeekTopTerminal();

                if (topTerminal.Type == GramSymbolType.Initial 
                    && sym.Type == GramSymbolType.Final)
                {
                    break;
                }
                else
                {
                    var relation = _gramMatrix.GetRelation(topTerminal.Type, sym.Type);

                    if (relation == '_')
                    {
                        isSuccessful = false;
                        break;
                    }
                    else if (relation == '=' || relation == '<')
                    {
                        Push(sym);
                        i++;
                    }
                    else if (relation == '>')
                    {
                        var topSequence = PopSequence();

                        if (IsRule(topSequence.Select(x => x.Type), out var ruleNumber))
                        {
                            var e = new GramSymbol(GramSymbolType.E, topSequence, ruleNumber);
                            Push(e);
                        }
                        else
                        {
                            isSuccessful = false;
                            break;
                        }
                    }
                }
            }

            if (isSuccessful)
            {
                return new SyntaxAnalyzingResult(isSuccessful, _memory[0]);
            }
            else
            {
                return new SyntaxAnalyzingResult(isSuccessful, symbolsToProcess[i]);
            }
        }
        
        private bool IsRule(IEnumerable<GramSymbolType> symbols, out int ruleNumber)
        {
            foreach (var rule in _gramRules)
            {
                if (rule.IsMatching(symbols))
                {
                    ruleNumber = rule.Number;
                    return true;
                }
            }

            ruleNumber = -1;
            return false;
        }

        private List<GramSymbol> PopSequence()
        {
            var result = new List<GramSymbol>();
            GramSymbol lastTerminal = null;
            GramSymbol lastSym = null;

            while (true)
            {
                var topSym = Peek();

                if (topSym.Type != GramSymbolType.Initial)
                {
                    if (topSym.IsTerminal)
                    {
                        if (lastTerminal == null)
                        {
                            Pop();
                            result.Add(topSym);
                        }
                        else if (_gramMatrix.GetRelation(topSym.Type, lastTerminal.Type) == '=')
                        {
                            Pop();
                            result.Add(topSym);
                        }
                        else
                        {
                            break;
                        }

                        lastTerminal = topSym;
                    }
                    else if (lastSym == null || lastSym.IsTerminal)
                    {
                        Pop();
                        result.Add(topSym);
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }

                lastSym = topSym;
            }

            result.Reverse();
            return result;
        }

        private GramSymbol Peek()
        {
            return _memory[0];
        }

        private GramSymbol Pop()
        {
            var value = Peek();
            _memory.RemoveAt(0);

            return value;
        }

        private GramSymbol PeekTopTerminal()
        {
            foreach (var sym in _memory)
            {
                if (sym.IsTerminal)
                {
                    return sym;
                }
            }

            throw new Exception();
        }

        private void ClearMemory()
        {
            _memory.Clear();
        }

        private void Push(GramSymbol symbol)
        {
            _memory.Insert(0, symbol);
        }
    }
}
