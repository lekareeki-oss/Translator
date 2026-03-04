using LexicalAnalyzer.FSM;

namespace LexicalAnalyzer.Analyzing
{
    public class LexicalAnalyzer
    {
        private Dictionary<(string, string), TokenType> _patterns = new();
        private HashSet<string> _startStates = new();
        private List<string> _continuousStates = new();

        private FiniteStateMachine _finiteStateMachine;
        private string _errorState;
        private string _finalState;
        private string _spacesState;

        public LexicalAnalyzer(FiniteStateMachine finiteStateMachine,
            string errorState, 
            string finalState, 
            string spacesState)
        {
            _finiteStateMachine = finiteStateMachine;
            _errorState = errorState;
            _finalState = finalState;
            _spacesState = spacesState;
        }

        public void RegisterPattern(string stateStart, string stateEnd, TokenType tokenType)
        {
            _patterns.Add((stateStart, stateEnd), tokenType);

            _startStates.Add(stateStart);
        }

        public void RegisterContinuousState(string state)
        {
            _continuousStates.Add(state);
        }

        public LexicalAnalyzingResult Analyze(string text)
        {
            var tokens = new List<TokenInfo>();

            _finiteStateMachine.ToInitialState();

            text = text + Symbols.Eof;

            string previousState = null;
            string tokenStartState = null;
            int tokenStartI = 0;
            var textLength = text.Length;

            for (int i = 0; i < textLength; i++)
            {
                var sym = text[i];

                _finiteStateMachine.ProcessSymbol(sym);
                
                var currentState = _finiteStateMachine.CurrentState;

                if ((IsTokenStartState(currentState) && 
                    !(currentState == previousState && IsContinuous(currentState)))
                    || currentState == _finalState
                    || currentState == _spacesState)
                {
                    var writeStartState = true;

                    if (tokenStartState != null)
                    {
                        if (TryGetTokenType(tokenStartState, previousState, out var tokenType))
                        {
                            var tokenValue = text.Substring(tokenStartI, i - tokenStartI);

                            tokens.Add(new TokenInfo(tokenType, tokenValue, tokenStartI));
                        }
                        else
                        {
                            writeStartState = false;
                        }
                    }

                    if (currentState != _spacesState && writeStartState)
                    {
                        tokenStartState = currentState;
                        tokenStartI = i;
                    }
                    else if (writeStartState)
                    {
                        tokenStartState = null;
                    }
                }

                previousState = currentState;

                if (currentState == _errorState)
                {
                    return new LexicalAnalyzingResult(tokens, i);
                }
            }

            return new LexicalAnalyzingResult(tokens);
        }

        private bool IsTokenStartState(string state)
        {
            return _startStates.Contains(state);
        }

        private bool IsContinuous(string state)
        {
            return _continuousStates.Contains(state);
        }

        private bool TryGetTokenType(string stateStart, string stateEnd, out TokenType tokenType)
        {
            return _patterns.TryGetValue((stateStart, stateEnd), out tokenType);
        }
    }
}
