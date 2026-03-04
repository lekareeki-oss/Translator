using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing
{
    public static class State
    {
        public const string WaitNewToken = "WaitNewToken";
        
        public const string Error = "Error";

        public const string Comment = "Comment";
        public const string CommentEnding = "CommentEnding";

        public const string Identifier = "Identifier";

        public const string If1 = "If1";
        public const string If2 = "If2";

        public const string Then1 = "Then1";
        public const string Then2 = "Then2";
        public const string Then3 = "Then3";
        public const string Then4 = "Then4";

        public const string Else1 = "Else1";
        public const string Else2 = "Else2";
        public const string Else3 = "Else3";
        public const string Else4 = "Else4";

        public const string Sign = "Sign";
        public const string Integer = "Integer";
        public const string Dot = "Dot";
        public const string AfterDotDigits = "AfterDotDigits";
        public const string E = "E";
        public const string DegreeSign = "DegreeSign";
        public const string Degree = "Degree";

        public const string Separator = "Separator";

        public const string ComparisonOperator = "ComparisonOperator";
        public const string Assignment1 = "Assignment1";
        public const string Assignment2 = "Assignment2";

        public const string Final = "Final";
    }
}
