using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.Optimization
{
    public class TriadToRemove
    {
        public TriadToRemove(Triad triad, int sameTriadNumber)
        {
            Triad = triad;
            SameTriadNumber = sameTriadNumber;
        }

        public Triad Triad { get; private set; }
        public int SameTriadNumber { get; private set; }
    }
}
