
using LexicalAnalyzer.FSM;

namespace LexicalAnalyzer.FSM
{
    public class FiniteStateMachine
    {
        private string _initialState;


        private FiniteStateMachineTransitions _transitions;
       
        public string CurrentState { get; private set; }

        public FiniteStateMachine(string initialState, string errorState)
        {
            _initialState = initialState;

            _transitions = new FiniteStateMachineTransitions(errorState);

            CurrentState = _initialState;
        }

        public IStateTransitionsBuilder AddTransitionFromState(string state)
        {
            return _transitions.AddTransitionFromState(state);
        }

        public void AddTransitionByAnySymbol(string initialState, string finalState,
            IEnumerable<char> symsToExcept)
        {
            _transitions.AddTransitionByAnySymbol(initialState, finalState, symsToExcept);
        }

        public void DuplicateTransitions(string referenceState, string stateRecipient)
        {
            _transitions.DuplicateTransitions(referenceState, stateRecipient);
        }

        public void ProcessSymbol(char sym)
        {
            CurrentState = _transitions.GetNextState(CurrentState, sym);
        }

        public void ToInitialState()
        {
            CurrentState = _initialState;
        }
    }
}
