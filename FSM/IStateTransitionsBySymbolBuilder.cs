namespace LexicalAnalyzer.FSM
{
    public interface IStateTransitionsBySymbolBuilder
    {
        void ToState(string state);
    }
}