

namespace LexicalAnalyzer.FSM
{
    public class FiniteStateMachineTransitions
    {
        private Dictionary<string, Dictionary<char, string>> _transitions = new();
        private Dictionary<string, AnySymbolTransitionRegistration> _anySymbolTransitions = new();
        private string _defaultErrorState;

        public FiniteStateMachineTransitions(string defaultErrorState)
        {
            _defaultErrorState = defaultErrorState;
        }

        public IStateTransitionsBuilder AddTransitionFromState(string state)
        {
            if (!_transitions.TryGetValue(state, out var certainStateTransitions))
            {
                certainStateTransitions = new Dictionary<char, string>();
                _transitions.Add(state, certainStateTransitions);
            }

            return new StateTransitionsBuilder(
                (sym, finalState) => certainStateTransitions[sym] = finalState);
        }

        public void AddTransitionByAnySymbol(string initialState, string finalState, 
            IEnumerable<char> symsToExcept)
        {
            _anySymbolTransitions.Add(initialState,
                new AnySymbolTransitionRegistration(finalState, symsToExcept));
        }

        public void DuplicateTransitions(string referenceState, string stateRecipient)
        {
            if (_transitions.TryGetValue(referenceState, out var referenceStateTransition))
            {
                if (!_transitions.TryGetValue(stateRecipient, out var transitions))
                {
                    transitions = new Dictionary<char, string>();
                    _transitions.Add(stateRecipient, transitions);
                }

                foreach (var kv in referenceStateTransition)
                {
                    transitions.Add(kv.Key, kv.Value);
                }
            }

            if (_anySymbolTransitions.TryGetValue(referenceState, out var referenceStateRegistration))
            {
                _anySymbolTransitions[stateRecipient] = referenceStateRegistration;
            }
        }

        public string GetNextState(string state, char sym)
        {
            if (_transitions.TryGetValue(state, out var certatinStateTransition)
                && certatinStateTransition.TryGetValue(sym, out var finalState))
            {
                return finalState;
            }
            else if (_anySymbolTransitions.TryGetValue(state, out var transitionInfo)
                && !transitionInfo.SymbolsToExcept.Contains(sym))
            {
                return transitionInfo.FinalState;
            }
            else
            {
                return _defaultErrorState;
            }
        }

        private delegate void DefineTransitionDelegate(char triggerSym, string finalState);

        private delegate void DefineFinalStateDelegate(string finalState);

        private class StateTransitionsBuilder : IStateTransitionsBuilder
        {
            private DefineTransitionDelegate _createTransitionDelegate;

            public StateTransitionsBuilder(DefineTransitionDelegate createTransitionDelegate)
            {
                _createTransitionDelegate = createTransitionDelegate;
            }

            public IStateTransitionsBySymbolBuilder BySymbol(char sym)
            {
                return new StateTransitionsBySymbolBuilder(
                    finalState => _createTransitionDelegate.Invoke(sym, finalState));
            }
        }

        private class StateTransitionsBySymbolBuilder : IStateTransitionsBySymbolBuilder
        {
            private DefineFinalStateDelegate _defineTransitionDelegate;

            public StateTransitionsBySymbolBuilder(DefineFinalStateDelegate defineTransitionDelegate)
            {
                _defineTransitionDelegate = defineTransitionDelegate;
            }

            public void ToState(string state)
            {
                _defineTransitionDelegate.Invoke(state);
            }
        }

        private class AnySymbolTransitionRegistration
        {
            public string FinalState { get; private set; }
            private char[] _symbolsToExcept;

            public AnySymbolTransitionRegistration(string finalState, IEnumerable<char> symbolsToExcept)
            {
                FinalState = finalState;
                _symbolsToExcept = symbolsToExcept.ToArray();
            }

            public IEnumerable<char> SymbolsToExcept => _symbolsToExcept;
        }
    }
}
