using LexicalAnalyzer.Analyzing.Optimization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace LexicalAnalyzer.ViewModels
{
    public class TriadsViewModel : ViewModel
    {
        private FlowDocument _initialTriads;
        private FlowDocument _packedTriads;
        private FlowDocument _sameOptimizedTriads;
        
        public void SetInitialTriads(IEnumerable<Triad> triads)
        {
            InitialTriads = TriadsToFlowDocument(triads);

            var packedTriads = TriadsUtility.OptimizeByPacking(triads);

            PackedTriads = TriadsToFlowDocument(packedTriads);

            SameOptimizedTriads = TriadsToFlowDocument(TriadsUtility.OptimizeWithSame(packedTriads));
        }

        private static FlowDocument TriadsToFlowDocument(IEnumerable<Triad> triads)
        {
            var triadsToStr = string.Join('\n', triads);

            return new FlowDocument(new Paragraph(new Run(triadsToStr)));
        }

        public FlowDocument InitialTriads
        {
            get
            {
                return _initialTriads;
            }
            set
            {
                _initialTriads = value;
                OnPropertyChanged();
            }
        }

        public FlowDocument PackedTriads
        {
            get
            {
                return _packedTriads;
            }
            set
            {
                _packedTriads = value;
                OnPropertyChanged();
            }
        }

        public FlowDocument SameOptimizedTriads
        {
            get
            {
                return _sameOptimizedTriads;
            }
            set
            {
                _sameOptimizedTriads = value;
                OnPropertyChanged();
            }
        }
    }
}
