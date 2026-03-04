

using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using System.Collections.ObjectModel;

namespace LexicalAnalyzer.ViewModels
{
    public class SyntaxTreeViewModel : ViewModel
    {
        private List<GramSymbol> _tree = new();

        public List<GramSymbol> Tree
        {
            get => _tree;
            set
            {
                _tree = value;
                OnPropertyChanged();
            }
        }
    }
}
