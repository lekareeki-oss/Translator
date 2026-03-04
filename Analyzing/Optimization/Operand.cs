namespace LexicalAnalyzer.Analyzing.Optimization
{
    public class Operand
    {
        public OperandType Type { get; private set; }

        public string VariableId { get; set; } = "";
        public float ConstValue { get; set; }
        public int DependencyNumber { get; set; }

        public Operand(string variableId)
        {
            Type = OperandType.Variable;
            VariableId = variableId;
        }

        public Operand(float value)
        {
            Type = OperandType.Const;
            ConstValue = value;
        }

        public Operand(int dependencyNumber)
        {
            Type = OperandType.Dependency;
            DependencyNumber = dependencyNumber;
        }

        public override string ToString()
        {
            if (Type == OperandType.Dependency)
            {
                return $"^{DependencyNumber}";
            }

            return Type == OperandType.Variable ? VariableId : ConstValue.ToString();
        }

        public bool IsEqual(Operand other)
        {
            return other.Type == Type && ((Type == OperandType.Variable && VariableId == other.VariableId)
                || (Type == OperandType.Const && ConstValue == other.ConstValue)
                || (Type == OperandType.Dependency && DependencyNumber == other.DependencyNumber));
        }
    }
}
