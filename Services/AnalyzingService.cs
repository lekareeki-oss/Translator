using LexicalAnalyzer.Analyzing;
using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using LexicalAnalyzer.FSM;

namespace LexicalAnalyzer.Services
{
    public class AnalyzingService
    {
        private Analyzing.LexicalAnalyzer _lexicalAnalyzer;
        private StackMemoryMachine _stackMemoryMachine;

        private FiniteStateMachine ConfigureFsm()
        {
            var fsm = new FiniteStateMachine(State.WaitNewToken, State.Error);

            // Пробелы
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            // Разделитель
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol(';')
                .ToState(State.Separator);

            // Операторы
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);

            // Присваивание
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol(':')
                .ToState(State.Assignment1);

            fsm.AddTransitionFromState(State.Assignment1)
                .BySymbol('=')
                .ToState(State.Assignment2);

            // Комментарий
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionByAnySymbol(State.Comment, State.Comment, "{}");

            fsm.AddTransitionFromState(State.Comment)
                .BySymbol('}')
                .ToState(State.CommentEnding);

            // Идентификатор
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbols(Symbols.Letters_, "ite")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Identifier)
                .BySymbols(Symbols.Letters_)
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Identifier)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Identifier)
                .BySymbol(';')
                .ToState(State.Separator);

            fsm.AddTransitionFromState(State.Identifier)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Identifier)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Identifier)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Identifier)
                .BySymbol('{')
                .ToState(State.Comment);

            // Ключевое слово if
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol('i')
                .ToState(State.If1);

            fsm.AddTransitionFromState(State.If1)
                .BySymbol('f')
                .ToState(State.If2);

            fsm.AddTransitionFromState(State.If1)
                .BySymbols(Symbols.Letters_, "f")
                .ToState(State.If2);

            fsm.AddTransitionFromState(State.If1)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.If1)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.If1)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.If1)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.If1)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.If2)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.If2)
                .BySymbols(Symbols.Letters_)
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.If2)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.If2)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.If2)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.If2)
                .BySymbol('{')
                .ToState(State.Comment);

            //Ключевое слово then
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol('t')
                .ToState(State.Then1);

            fsm.AddTransitionFromState(State.Then1)
                .BySymbol('h')
                .ToState(State.Then2);

            fsm.AddTransitionFromState(State.Then1)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Then1)
                .BySymbols(Symbols.Letters_, "h")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Then1)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Then1)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Then1)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Then1)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Then2)
                .BySymbol('e')
                .ToState(State.Then3);

            fsm.AddTransitionFromState(State.Then2)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Then2)
                .BySymbols(Symbols.Letters_, "e")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Then2)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Then2)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Then2)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Then2)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Then3)
                .BySymbol('n')
                .ToState(State.Then4);

            fsm.AddTransitionFromState(State.Then3)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Then3)
                .BySymbols(Symbols.Letters_, "n")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Then3)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Then3)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Then3)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Then3)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Then4)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Then4)
                .BySymbols(Symbols.Letters_)
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Then4)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Then4)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Then4)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Then4)
                .BySymbol('{')
                .ToState(State.Comment);

            //Ключевое слово else
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol('e')
                .ToState(State.Else1);

            fsm.AddTransitionFromState(State.Else1)
                .BySymbol('l')
                .ToState(State.Else2);

            fsm.AddTransitionFromState(State.Else1)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Else1)
                .BySymbols(Symbols.Letters_, "l")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Else1)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Else1)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Else1)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Else1)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Else2)
                .BySymbol('s')
                .ToState(State.Else3);

            fsm.AddTransitionFromState(State.Else2)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Else2)
                .BySymbols(Symbols.Letters_, "s")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Else2)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Else2)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Else2)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Else2)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Else3)
                .BySymbol('e')
                .ToState(State.Else4);

            fsm.AddTransitionFromState(State.Else3)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Else3)
                .BySymbols(Symbols.Letters_, "e")
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Else3)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Else3)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Else3)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Else3)
                .BySymbol('{')
                .ToState(State.Comment);

            fsm.AddTransitionFromState(State.Else4)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);

            fsm.AddTransitionFromState(State.Else4)
                .BySymbols(Symbols.Letters_)
                .ToState(State.Identifier);

            fsm.AddTransitionFromState(State.Else4)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Else4)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Else4)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Else4)
                .BySymbol('{')
                .ToState(State.Comment);

            //Числа (целая часть)
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol('-')
                .ToState(State.Sign);

            fsm.AddTransitionFromState(State.Sign)
                .BySymbols(Symbols.Digits)
                .ToState(State.Integer);

            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbols(Symbols.Digits)
                .ToState(State.Integer);

            fsm.AddTransitionFromState(State.Integer)
                .BySymbols(Symbols.Digits)
                .ToState(State.Integer);

            fsm.AddTransitionFromState(State.Integer)
                .BySymbols(Symbols.Spaces)
                .ToState(State.WaitNewToken);
            fsm.AddTransitionFromState(State.Integer)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Integer)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Integer)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Integer)
                .BySymbol('{')
                .ToState(State.Comment);

            //Числа (с плавающей точкой)
            fsm.AddTransitionFromState(State.Integer)
                .BySymbol('.')
                .ToState(State.Dot);

            fsm.AddTransitionFromState(State.Dot)
                .BySymbols(Symbols.Digits)
                .ToState(State.AfterDotDigits);

            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbols(Symbols.Digits)
                .ToState(State.AfterDotDigits);

            fsm.AddTransitionFromState(State.AfterDotDigits)
               .BySymbols(Symbols.Spaces)
               .ToState(State.WaitNewToken);
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbol('{')
                .ToState(State.Comment);

            //Числа (с плавающей точкой в логарфмической форме)
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbol('e')
                .ToState(State.E);

            fsm.AddTransitionFromState(State.E)
                .BySymbols("+-")
                .ToState(State.DegreeSign);

            fsm.AddTransitionFromState(State.DegreeSign)
                .BySymbols(Symbols.Digits)
                .ToState(State.Degree);

            fsm.AddTransitionFromState(State.Degree)
                .BySymbols(Symbols.Digits)
                .ToState(State.Degree);

            fsm.AddTransitionFromState(State.Degree)
               .BySymbols(Symbols.Spaces)
               .ToState(State.WaitNewToken);
            fsm.AddTransitionFromState(State.Degree)
                .BySymbol(';')
                .ToState(State.Separator);
            fsm.AddTransitionFromState(State.Degree)
                .BySymbols(Symbols.Operators)
                .ToState(State.ComparisonOperator);
            fsm.AddTransitionFromState(State.Degree)
                .BySymbol(':')
                .ToState(State.Assignment1);
            fsm.AddTransitionFromState(State.Degree)
                .BySymbol('{')
                .ToState(State.Comment);

            // Повторяем переходы для некоторых состояний
            fsm.DuplicateTransitions(State.WaitNewToken, State.Separator);
            fsm.DuplicateTransitions(State.WaitNewToken, State.ComparisonOperator);
            fsm.DuplicateTransitions(State.WaitNewToken, State.Assignment2);
            fsm.DuplicateTransitions(State.WaitNewToken, State.CommentEnding);

            // Переход к конечноому состоянию

            fsm.AddTransitionFromState(State.Identifier)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Integer)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.If1)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.If2)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Else1)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Else2)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Else3)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Else4)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Then1)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Then2)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Then3)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Then4)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Separator)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.ComparisonOperator)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Degree)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.AfterDotDigits)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.CommentEnding)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Comment)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.WaitNewToken)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);
            fsm.AddTransitionFromState(State.Assignment2)
                .BySymbol(Symbols.Eof)
                .ToState(State.Final);

            return fsm;
        }

        private void InitializeLexicalAnalyzer()
        {
            _lexicalAnalyzer = new Analyzing.LexicalAnalyzer(ConfigureFsm(), State.Error, State.Final, State.WaitNewToken);

            _lexicalAnalyzer.RegisterPattern(State.Identifier, State.Identifier, TokenType.Identifier);

            _lexicalAnalyzer.RegisterPattern(State.If1, State.If2, TokenType.KeyWordIf);
            _lexicalAnalyzer.RegisterPattern(State.If1, State.If1, TokenType.Identifier);

            _lexicalAnalyzer.RegisterPattern(State.Else1, State.Else1, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Else1, State.Else2, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Else1, State.Else3, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Else1, State.Else4, TokenType.KeyWordElse);

            _lexicalAnalyzer.RegisterPattern(State.Then1, State.Then4, TokenType.KeyWordThen);
            _lexicalAnalyzer.RegisterPattern(State.Then1, State.Then1, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Then1, State.Then2, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Then1, State.Then3, TokenType.Identifier);

            _lexicalAnalyzer.RegisterPattern(State.ComparisonOperator, State.ComparisonOperator, TokenType.ComparisonOperator);

            _lexicalAnalyzer.RegisterPattern(State.If1, State.Identifier, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Else1, State.Identifier, TokenType.Identifier);
            _lexicalAnalyzer.RegisterPattern(State.Then1, State.Identifier, TokenType.Identifier);

            _lexicalAnalyzer.RegisterPattern(State.Assignment1, State.Assignment2, TokenType.Assignment);

            _lexicalAnalyzer.RegisterPattern(State.Sign, State.Integer, TokenType.Float);
            _lexicalAnalyzer.RegisterPattern(State.Integer, State.Integer, TokenType.Float);

            _lexicalAnalyzer.RegisterPattern(State.Sign, State.AfterDotDigits, TokenType.Float);
            _lexicalAnalyzer.RegisterPattern(State.Integer, State.AfterDotDigits, TokenType.Float);

            _lexicalAnalyzer.RegisterPattern(State.Sign, State.Degree, TokenType.Float);
            _lexicalAnalyzer.RegisterPattern(State.Integer, State.Degree, TokenType.Float);

            _lexicalAnalyzer.RegisterPattern(State.Comment, State.CommentEnding, TokenType.Comment);
            _lexicalAnalyzer.RegisterPattern(State.Comment, State.Comment, TokenType.Comment);

            _lexicalAnalyzer.RegisterPattern(State.Separator, State.Separator, TokenType.Separator);

            _lexicalAnalyzer.RegisterContinuousState(State.Identifier);
            _lexicalAnalyzer.RegisterContinuousState(State.Integer);
            _lexicalAnalyzer.RegisterContinuousState(State.Comment);
        }

        private void InitializeSyntaxAnalyzer()
        {
            var gramMatrix = new GramMatrix(
                new GramMatrixRowDefinition(GramSymbolType.Separator,  "_________>"),
                new GramMatrixRowDefinition(GramSymbolType.If,         ">_=_<<<___"),
                new GramMatrixRowDefinition(GramSymbolType.Then,       "><_=<<<<__"),
                new GramMatrixRowDefinition(GramSymbolType.Else,       "><_><<<<__"),
                new GramMatrixRowDefinition(GramSymbolType.Id,         ">_>>__>>__"),
                new GramMatrixRowDefinition(GramSymbolType.Float,      ">_>>__>___"),
                new GramMatrixRowDefinition(GramSymbolType.Operator,   "__>><<____"),
                new GramMatrixRowDefinition(GramSymbolType.Assignment, ">_>><<____"),
                new GramMatrixRowDefinition(GramSymbolType.Initial,    "<<__<__<__"),
                new GramMatrixRowDefinition(GramSymbolType.Final,      "__________"));

            var gramRules = new GramRule[]
            {
                new GramRule(GramRuleNumbers.Program, [GramSymbolType.E, GramSymbolType.Separator]),

                new GramRule(GramRuleNumbers.CompleteIf,
                [GramSymbolType.If, GramSymbolType.E, GramSymbolType.Then, GramSymbolType.E, GramSymbolType.Else, GramSymbolType.E]),

                new GramRule(GramRuleNumbers.IncompleteIf, 
                [GramSymbolType.If, GramSymbolType.E, GramSymbolType.Then, GramSymbolType.E]),

                new GramRule(GramRuleNumbers.Assignment,
                    [GramSymbolType.E, GramSymbolType.Assignment, GramSymbolType.E]),

                new GramRule(GramRuleNumbers.Comparison,
                    [GramSymbolType.E, GramSymbolType.Operator, GramSymbolType.E]),

                new GramRule(GramRuleNumbers.Constant, [GramSymbolType.Float]),

                new GramRule(GramRuleNumbers.Identifier,
                    [GramSymbolType.Id]),
            };

            _stackMemoryMachine = new StackMemoryMachine(gramMatrix, gramRules);
        }

        public AnalyzingService()
        {
            InitializeLexicalAnalyzer();
            InitializeSyntaxAnalyzer();
        }

        public AnalyzingResult Analyze(string text)
        {
            var lexicalAnalyzingResult = _lexicalAnalyzer.Analyze(text);

            var gramSymbols = lexicalAnalyzingResult.Tokens
                .Select(x => new GramSymbol(x.Type.ToGramSymbolType(), x.Value, x.StartPosition))
                .Where(x => x.Type != GramSymbolType.Undefined)
                .ToArray();

            var syntaxAnalyzingResult = _stackMemoryMachine.Process(gramSymbols);

            return new AnalyzingResult(lexicalAnalyzingResult, syntaxAnalyzingResult);
        }
    }
}
