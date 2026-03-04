using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Analyzing.Optimization
{
    public class Triad
    {
        public Triad(int number, TriadType type, Operand firstOperand, Operand secondOperand)
        {
            Number = number;
            Type = type;
            FirstOperand = firstOperand;
            SecondOperand = secondOperand;
        }

        public int Number { get; set; }
        public TriadType Type { get; set; }

        public Operand FirstOperand { get; set; }
        public Operand SecondOperand { get; set; }

        public override string ToString()
        {
            if (Type == TriadType.Nop)
            {
                return $"{Number}. nop [0, 0]";
            }
            else if (Type == TriadType.If)
            {
                return $"{Number}. if [{FirstOperand}, {SecondOperand}]";
            }
            else if (Type == TriadType.Jmp)
            {
                return $"{Number}. jmp [{FirstOperand}, 0]";
            }
            else if (Type == TriadType.Assign)
            {
                return $"{Number}. := [{FirstOperand}, {SecondOperand}]";
            }
            else if (Type == TriadType.Less)
            {
                return $"{Number}. < [{FirstOperand}, {SecondOperand}]";
            }
            else if (Type == TriadType.Greater)
            {
                return $"{Number}. > [{FirstOperand}, {SecondOperand}]";
            }
            else if (Type == TriadType.Equals)
            {
                return $"{Number}. = [{FirstOperand}, {SecondOperand}]";
            }

            return "-";
        }

        public bool IsEqual(Triad other)
        {
            return other.Type == Type
                && other.FirstOperand.IsEqual(FirstOperand)
                && other.SecondOperand.IsEqual(SecondOperand);
        }
    }
}
