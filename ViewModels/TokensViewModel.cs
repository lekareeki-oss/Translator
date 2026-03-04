using System.Collections.ObjectModel;

namespace LexicalAnalyzer.ViewModels
{
    public class TokensViewModel : ViewModel
    {
        public TokensViewModel()
        {
            Tokens = new ObservableCollection<TokenInfo>();
        }

        public void UpdateTable(IEnumerable<TokenInfo> tokens)
        {
            Tokens.Clear();

            foreach (var token in tokens)
            {
                Tokens.Add(token);
            }
        }

        public ObservableCollection<TokenInfo> Tokens { get; private set; }
    }
}
