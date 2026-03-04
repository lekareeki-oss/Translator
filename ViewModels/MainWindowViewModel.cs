using LexicalAnalyzer.Analyzing.Optimization;
using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using LexicalAnalyzer.Services;
using System.Collections.ObjectModel;


namespace LexicalAnalyzer.ViewModels
{
    public class MainWindowViewModel : ViewModel
    {
        public MainWindowViewModel(AnalyzingService analyzingService)
        {
            TokensVm = new TokensViewModel();
            SyntaxTreeVm = new SyntaxTreeViewModel();
            TriadsVm = new TriadsViewModel();

            PrepareFileVm = new PrepareFileViewModel(
                analyzingService,
                TokensVm.UpdateTable,
                sym => SyntaxTreeVm.Tree = new List<GramSymbol>() { sym },
                () => 
                {
                    SyntaxTreeVm.Tree = new();
                    TriadsVm.SetInitialTriads(Enumerable.Empty<Triad>());
                },
                triads => TriadsVm.SetInitialTriads(triads));
        }

        public PrepareFileViewModel PrepareFileVm { get; private set; }

        public TokensViewModel TokensVm { get; private set; }

        public SyntaxTreeViewModel SyntaxTreeVm { get; private set; }

        public TriadsViewModel TriadsVm { get; private set; }
    }
}
