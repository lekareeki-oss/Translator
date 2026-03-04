using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.Optimization
{
    public static class TriadsUtility
    {
        public static List<Triad> OptimizeByPacking(IEnumerable<Triad> triads)
        {
            var result = triads.ToList();
            var triadsToRemove = new List<Triad>();

            while (true)
            {
                Triad triadToPack = null;
                int move = 0;

                foreach (var triad in result)
                {
                    if (triadToPack != null)
                    {
                        if (triad.Type == TriadType.If 
                            && triad.FirstOperand.Type == OperandType.Dependency
                            && triad.FirstOperand.DependencyNumber == triadToPack.Number)
                        {
                            if (ComparisonResult(triadToPack))
                            {
                                triadsToRemove.Add(triad);
                                move += 1;
                            }
                            else
                            {
                                triad.Type = TriadType.Jmp;
                                triad.FirstOperand = triad.SecondOperand;
                                triad.SecondOperand = new Operand(0.0f);
                            }
                            
                        }

                        triad.Number -= move;

                        AddMoveIfDependency(triad.FirstOperand, move);
                        AddMoveIfDependency(triad.SecondOperand, move);
                    }
                    else
                    {
                        if (IsComparison(triad)
                        && triad.FirstOperand.Type == OperandType.Const
                        && triad.SecondOperand.Type == OperandType.Const)
                        {
                            triadToPack = triad;
                            triadsToRemove.Add(triadToPack);
                            move += 1;
                        }
                    }
                }

                if (triadsToRemove.Any())
                {
                    foreach(var triad in triadsToRemove)
                    {
                        result.Remove(triad);
                    }
                }
                else
                {
                    break;
                }

                triadsToRemove.Clear();
            }

            return result;
        }

        public static List<Triad> OptimizeWithSame(IEnumerable<Triad> triads)
        {
            var result = triads.ToList();

            var uniqueTriads = new List<Triad>();
            var triadsToRemove = new Dictionary<int, TriadToRemove>();
            int move = 0;

            foreach (var triad in result)
            {
                if (IsComparison(triad) && TryGetSameTriadNumber(uniqueTriads, triad, out var sameTriadNumber))
                {
                    triadsToRemove.Add(triad.Number, new TriadToRemove(triad, sameTriadNumber));
                    RecountMove(uniqueTriads, triad.Number - move);
                    move += 1;
                }
                else
                {
                    uniqueTriads.Add(triad);

                    triad.Number -= move;

                    ProcessIfDependency(triad.FirstOperand, move, uniqueTriads, triadsToRemove);
                    ProcessIfDependency(triad.SecondOperand, move, uniqueTriads, triadsToRemove);
                }
            }

            foreach (var triad in triadsToRemove.Values)
            {
                result.Remove(triad.Triad);
            }

            return result;
        }

        private static bool TryGetSameTriadNumber(List<Triad> uniqueTriads, Triad triad, out int sameTriadNumber)
        {
            foreach (var uniqueTriad in uniqueTriads)
            {
                if (uniqueTriad.IsEqual(triad))
                {
                    sameTriadNumber = uniqueTriad.Number;
                    return true;
                }
            }

            sameTriadNumber = -1;
            return false;
        }

        private static bool ComparisonResult(Triad comparison)
        {
            if (comparison.Type == TriadType.Equals)
            {
                return comparison.FirstOperand.ConstValue == comparison.SecondOperand.ConstValue;
            }
            else if (comparison.Type == TriadType.Less)
            {
                return comparison.FirstOperand.ConstValue < comparison.SecondOperand.ConstValue;
            }
            else
            {
                return comparison.FirstOperand.ConstValue > comparison.SecondOperand.ConstValue;
            }
        }

        private static void RecountMove(List<Triad> processedTriads, int removedTriadNumber)
        {
            foreach (var triad in processedTriads)
            {
                if (triad.Type == TriadType.If 
                    && triad.SecondOperand.DependencyNumber > removedTriadNumber)
                {
                    triad.SecondOperand.DependencyNumber -= 1;
                }
                else if (triad.Type == TriadType.Jmp
                    && triad.FirstOperand.DependencyNumber > removedTriadNumber)
                {
                    triad.FirstOperand.DependencyNumber -= 1;
                }
            }
        }

        private static void ProcessIfDependency(Operand operand, int move, List<Triad> uniqueTriads,
            Dictionary<int, TriadToRemove> triadsToRemove)
        {
            if (operand.Type != OperandType.Dependency)
            {
                return;
            }

            if (triadsToRemove.TryGetValue(operand.DependencyNumber, out var triadToRemove))
            {
                operand.DependencyNumber = triadToRemove.SameTriadNumber;
            }
            else
            {
                operand.DependencyNumber -= move;
            }
        }

        private static void AddMoveIfDependency(Operand operand, int move)
        {
            if (operand.Type == OperandType.Dependency)
            {
                operand.DependencyNumber -= move;
            }
        }

        private static bool IsComparison(Triad triad)
        {
            return triad.Type == TriadType.Equals
                || triad.Type == TriadType.Greater
                || triad.Type == TriadType.Less;
        }
    }
}
