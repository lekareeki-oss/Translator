
namespace LexicalAnalyzer.FSM
{
    public interface IStateTransitionsBuilder
    {
        IStateTransitionsBySymbolBuilder BySymbol(char sym);

        IStateTransitionsBySymbolBuilder BySymbols(IEnumerable<char> syms, IEnumerable<char> except=null)
        {
            if (except != null)
            {
                syms = syms.Except(except);
            }

            var builders = new List<IStateTransitionsBySymbolBuilder>();

            foreach (var sym in syms)
            {
                builders.Add(BySymbol(sym));
            }

            return new CompositeStateTransitionsBySymbolBuilder(builders);
        }

        private class CompositeStateTransitionsBySymbolBuilder : IStateTransitionsBySymbolBuilder
        {
            private IStateTransitionsBySymbolBuilder[] _builders;

            public CompositeStateTransitionsBySymbolBuilder(
                IEnumerable<IStateTransitionsBySymbolBuilder> builders)
            {
                _builders = builders.ToArray();
            }

            public void ToState(string state)
            {
                foreach (var builder in _builders)
                {
                    builder.ToState(state);
                }
            }
        }
    }
}