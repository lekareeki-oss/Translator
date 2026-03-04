using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer
{
    public static class TokenTypeEx
    {
        public static string ToStr(this TokenType type)
        {
            return type switch
            {
                TokenType.Comment => "Комментарий",
                TokenType.Assignment => "Оператор присваивания",
                TokenType.ComparisonOperator => "Оператор сравнения",
                TokenType.Float => "Число с плавающей точкой",
                TokenType.Identifier => "Идентификатор",
                TokenType.Integer => "Целое число",
                TokenType.KeyWordElse => "Ключевое слово else",
                TokenType.KeyWordIf => "Ключевое слово if",
                TokenType.KeyWordThen => "Ключевое слово then",
                TokenType.Separator => "Разделитель",
                _ => "Неизвестная лексема"
            };
        }

        public static GramSymbolType ToGramSymbolType(this TokenType type)
        {
            return type switch
            {
                TokenType.Comment => GramSymbolType.Undefined,
                TokenType.Assignment => GramSymbolType.Assignment,
                TokenType.ComparisonOperator => GramSymbolType.Operator,
                TokenType.Float => GramSymbolType.Float,
                TokenType.Identifier => GramSymbolType.Id,
                TokenType.Integer => GramSymbolType.Float,
                TokenType.KeyWordElse => GramSymbolType.Else,
                TokenType.KeyWordIf => GramSymbolType.If,
                TokenType.KeyWordThen => GramSymbolType.Then,
                TokenType.Separator => GramSymbolType.Separator,
                _ => GramSymbolType.Undefined
            };
        }
    }
}
