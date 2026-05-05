using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LScript
{
    public class Lexer
    {
        private static readonly Dictionary<string, TokenType> keywords = new Dictionary<string, TokenType>()
        {
            { "if", TokenType.If},
            { "while", TokenType.While},
            { "def", TokenType.Def},
            { "return", TokenType.Return},
            { "random", TokenType.Random},
            { "int", TokenType.IntegerType},
            { "float", TokenType.FloatType},
            { "bool", TokenType.BoolType},
            { "void", TokenType.VoidType},
            { "print", TokenType.PrintLine},
            { "read", TokenType.ReadLine},
        };
        private static readonly Dictionary<string, TokenType> keySymbols = new Dictionary<string, TokenType>()
        {
            { "=", TokenType.Assignment},
            { ";", TokenType.LineEnd},
            { ",", TokenType.Comma},
            { "+", TokenType.Plus},
            { "-", TokenType.Minus},
            { "*", TokenType.Multiply},
            { "/", TokenType.Divide},
            { "%", TokenType.Modulo},
            { "(", TokenType.BracketOpen},
            { ")", TokenType.BracketClose},
            { "{", TokenType.CurlyOpen},
            { "}", TokenType.CurlyClose},
            { "==", TokenType.Equal},
            { "!=", TokenType.NotEqual},
            { ">", TokenType.Greater},
            { "<", TokenType.Lesser},
            { ">=", TokenType.GreaterEquals},
            { "<=", TokenType.LesserEquals},
            { "&&", TokenType.And},
            { "||", TokenType.Or},
        };

        private static readonly string[] keySymbolsTokens = keySymbols.Keys.OrderByDescending(k => k.Length).ToArray();

        private int index_ = 0;
        private char[] line_ = { };

        public List<Token> Tokenize(string line)
        {
            line_ = Regex.Replace(line, @"\s+", " ").ToCharArray();
            index_ = 0;
            List<Token> tokens = new List<Token>();
            RemoveWhiteSpaces();
            while (!Finished())
            {
                tokens.Add(GetNextToken());
            }
            return tokens;
        }


        private Token GetNextToken()
        {
            char c = Get();
            foreach(string symbol in keySymbolsTokens)
            {
                if (MatchToSymbol(symbol))
                {
                    Consume(symbol.Length);
                    RemoveWhiteSpaces();
                    return new Token("", keySymbols[symbol]);
                }
            }

            if(c == '"')
            {
                return CreateStringToken();
            }

            string tokenString = "";

            while (!Finished() && c != ' ' && !NextIsKeySymbol())
            {
                tokenString += c;
                Consume();
                c = Get();
            }
            RemoveWhiteSpaces();
            return CreateToken(tokenString);
        }

        private bool NextIsKeySymbol()
        {
            foreach (string symbol in keySymbolsTokens)
            {
                if (MatchToSymbol(symbol))
                {
                    return true;
                }
            }
            return false;
        }

        private bool MatchToSymbol(string symbol)
        {
            if (index_ + symbol.Length > line_.Length) return false;

            for (int i = 0; i < symbol.Length; i++)
            {
                if (Peek(i) != symbol[i])
                {
                    return false;
                }
            }
            return true;
        }


        private Token CreateStringToken()
        {
            string result = "";
            Consume();
            while(!Finished() && Get() != '"')
            {
                result += Get();
                Consume();
            }
            if(Get() != '"')
            {
                Console.WriteLine("Error Lexing: Expected Closing \"");
                return new Token("", TokenType.Invalid);
            }
            Consume();
            RemoveWhiteSpaces();
            return new Token(result, TokenType.StringValue);
        }

        private Token CreateToken(string tokenString)
        {
            if (string.IsNullOrEmpty(tokenString))
            {
                Console.WriteLine("Error Lexing: Expected Token ");
                return new Token("", TokenType.Invalid);
            }
            TokenType type;
            if (keySymbols.TryGetValue(tokenString, out type))
            {
                return new Token("", type);
            }
            if (keywords.TryGetValue(tokenString.ToLower(), out type))
            {
                return new Token("", type);
            }    
            if (int.TryParse(tokenString, CultureInfo.InvariantCulture, out int intResult)) 
            {
                return new Token(intResult, TokenType.IntegerValue);
            }
            if (float.TryParse(tokenString, CultureInfo.InvariantCulture, out float floatResult))
            {
                return new Token(floatResult, TokenType.FloatValue);
            }
            if (IsBool(tokenString.ToLower(), out bool boolResult))
            {
                return new Token(boolResult, TokenType.BoolValue);
            }
            return new Token(tokenString, TokenType.Identifier);
        }

        private void RemoveWhiteSpaces()
        {
            char c = Get();
            while (!Finished() && c == ' ')
            {
                Consume();
                c = Get();
            }
        }

        private bool IsBool(string str, out bool result)
        {
            if(str == "true")
            {
                result = true;
                return true;
            }
            if (str == "false")
            {
                result = false;
                return true;
            }
            result = false;
            return false;
        }

        private char Get()
        {
            if (index_ < line_.Length) return line_[index_];
            return ' ';
        }
        private char Peek(int depth = 1)
        {
            if (index_+depth < line_.Length) return line_[index_+depth];
            return ' ';
        }

        private void Consume(int depth = 1)
        {
            index_+= depth;
        }

        private bool Finished()
        {
            return index_ >= line_.Length;
        }
    }
}
