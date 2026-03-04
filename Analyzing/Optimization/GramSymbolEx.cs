using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using System.Globalization;


namespace LexicalAnalyzer.Analyzing.Optimization
{
    public static class GramSymbolEx
    {
        public static List<Triad> ToTriads(this GramSymbol symbol)
        {
            var result = ToTriadsRecursive(symbol, 0);
            
            result.Add(new Triad(result[^1].Number + 1, TriadType.Nop, new Operand(0.0f), new Operand(0.0f)));

            return result;
        }

        private static List<Triad> ToTriadsRecursive(GramSymbol symbol, int firstTriadNumber)
        {
            var result = new List<Triad>();

            if (symbol.RuleNumber == GramRuleNumbers.Program)
            {
                result.AddRange(ToTriadsRecursive(symbol.Included[0], firstTriadNumber));
            }
            else if (symbol.RuleNumber == GramRuleNumbers.Assignment)
            {
                result.Add(GetTriadFromAssignment(symbol, firstTriadNumber));
            }
            else if (symbol.RuleNumber == GramRuleNumbers.Comparison)
            {
                result.Add(GetTriadFromComparison(symbol, firstTriadNumber));
            }
            else if (symbol.RuleNumber == GramRuleNumbers.IncompleteIf
                || symbol.RuleNumber == GramRuleNumbers.CompleteIf)
            {
                result.Add(GetTriadFromComparison(symbol.Included[1], firstTriadNumber));

                var triadsIfTrue = ToTriadsRecursive(symbol.Included[3], firstTriadNumber + 2);
                var lastThenTriadNumber = triadsIfTrue[^1].Number;

                int elseStart;

                if (symbol.RuleNumber == GramRuleNumbers.CompleteIf)
                {
                    elseStart = lastThenTriadNumber + 2;
                }
                else
                {
                    elseStart = lastThenTriadNumber + 1;
                }

                result.Add(new Triad(firstTriadNumber + 1, TriadType.If,
                            new Operand(firstTriadNumber),
                            new Operand(elseStart)));

                result.AddRange(triadsIfTrue);

                if (symbol.RuleNumber == GramRuleNumbers.CompleteIf)
                {
                    var triadsIfFalse = ToTriadsRecursive(symbol.Included[5], lastThenTriadNumber + 2);

                    result.Add(new Triad(lastThenTriadNumber + 1, TriadType.Jmp,
                        new Operand(triadsIfFalse[^1].Number + 1), new Operand(0.0f)));

                    result.AddRange(triadsIfFalse);
                }
            }

            return result;
        }

        private static Triad GetTriadFromAssignment(GramSymbol symbol, int number)
        {
            var firstOperand = new Operand(symbol.Included[0].Included[0].Value);
            var  secondOperand = GetOperandFromIdOrConst(symbol.Included[2].Included[0]);

            return new Triad(number, TriadType.Assign, firstOperand, secondOperand);
        }

        private static Triad GetTriadFromComparison(GramSymbol symbol, int number)
        {
            Operand firstOperand = GetOperandFromIdOrConst(symbol.Included[0].Included[0]);
            Operand secondOperand = GetOperandFromIdOrConst(symbol.Included[2].Included[0]);

            TriadType type;

            var oper = symbol.Included[1];

            if (oper.Value == "<")
            {
                type = TriadType.Less;
            }
            else if (oper.Value == ">")
            {
                type = TriadType.Greater;
            }
            else
            {
                type = TriadType.Equals;
            }

            return new Triad(number, type, firstOperand, secondOperand);
        }

        private static Operand GetOperandFromIdOrConst(GramSymbol symbol)
        {
            Operand operand;

            var i = 1.0e-1f;

            if (symbol.Type == GramSymbolType.Id)
            {
                operand = new Operand(symbol.Value);
            }
            else
            {
                operand = new Operand(float.Parse(symbol.Value, CultureInfo.InvariantCulture.NumberFormat));
            }

            return operand;
        }
    }
}
