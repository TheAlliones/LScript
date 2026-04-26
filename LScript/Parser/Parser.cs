using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public class Parser
    {
        List<Token> tokens_ = [];
        int index = 0;

        public List<ASTNode>? ParseTokens(List<Token> tokens)
        {
            List<ASTNode> statements = new List<ASTNode>();
            tokens_ = tokens;
            index = 0;
            while(index < tokens.Count)
            {
                ASTNode? node = ParseStatement();
                if (node == null) return null;
                statements.Add(node);
            }
            return statements;
        }


        private ASTNode? ParseStatement()
        {
            if (Get().type_ == TokenType.CurlyOpen)
            {
                return ParseBlock();
            }
            if (Get().type_ == TokenType.Def)
            {
                return ParseDef();
            }
            if (Get().type_ == TokenType.Identifier && Peek().type_ == TokenType.BracketOpen && Peek(2).type_ == TokenType.BracketClose)
            {
                return ParseFunction();
            }
            if (Get().type_ == TokenType.Identifier && Peek().type_ == TokenType.Assignment)
            {
                return ParseAssignment();
            }
            if (Get().type_ == TokenType.If)
            {
                return ParseIf();
            }
            if (Get().type_ == TokenType.While)
            {
                return ParseWhile();
            }
            if (Get().type_ == TokenType.PrintLine)
            {
                return ParsePrintLine();
            }
            return ParseError("Expected Statement");
        }
        private ASTNode? ParseBlock()
        {
            Consume(1);
            List<ASTNode> statements = new List<ASTNode> ();

            while(index < tokens_.Count && Get().type_ != TokenType.CurlyClose)
            {
                ASTNode? statement = ParseStatement();
                if (statement == null) return null;
                statements.Add(statement);
            }
            if(index >= tokens_.Count || Get().type_ != TokenType.CurlyClose)
            {
                return ParseError("Expected Closing Bracket");
            }
            Consume(1);
            return new ASTNode(ASTNodeType.Block,0,statements.ToArray());
        }
        private ASTNode? ParseDef()
        {
            Consume();
            if(Get().type_ != TokenType.Identifier) return ParseError("Expected Identifier For Def");
            string identifier = (string)Get().value_;
            Consume();
            if (Get().type_ != TokenType.BracketOpen) return ParseError("Expected Opening Brackets");
            Consume();
            if (Get().type_ != TokenType.BracketClose) return ParseError("Expected Closing Brackets");
            Consume();

            ASTNode? statement = ParseStatement();
            if (statement == null) return null;

            return new ASTNode(ASTNodeType.Def,identifier,[statement]);
        }
        private ASTNode? ParseFunction()
        {
            string identifier = (string)Get().value_;
            Consume(3);
            if (Get().type_ != TokenType.LineEnd) return ParseError("Expected Line End");
            Consume();

            return new ASTNode(ASTNodeType.Function, identifier, null);
        }
        private ASTNode? ParseAssignment()
        {
            string identifier = (string)Get().value_;
            Consume(2);

            ASTNode? expression = ParseExpression();
            if(expression == null) return null;

            if (Get().type_ != TokenType.LineEnd) return ParseError("Expected Line End");
            Consume();
            return new ASTNode(ASTNodeType.Assignment, identifier, [expression]);
        }
        private ASTNode? ParsePrintLine()
        {
            Consume(1);

            ASTNode? expression = ParseExpression();
            if (expression == null) return null;

            if (Get().type_ != TokenType.LineEnd) return ParseError("Expected Line End");
            Consume();
            return new ASTNode(ASTNodeType.Print,0, [expression]);
        }
        private ASTNode? ParseIf()
        {
            Consume(1);
            ASTNode? expression = ParseExpression();
            if (expression == null) return null;
            ASTNode? statement = ParseStatement();
            if (statement == null) return null;
            if (statement.type_ != ASTNodeType.Block)
            {
                statement = new ASTNode(ASTNodeType.Block,0,[statement]);
            }
            return new ASTNode(ASTNodeType.If,0,[expression,statement]);
        }
        private ASTNode? ParseWhile()
        {
            Consume(1);
            ASTNode? expression = ParseExpression();
            if (expression == null) return null;
            ASTNode? statement = ParseStatement();
            if (statement == null) return null;
            if (statement.type_ != ASTNodeType.Block)
            {
                statement = new ASTNode(ASTNodeType.Block, 0, [statement]);
            }
            return new ASTNode(ASTNodeType.While,0,[expression, statement]);
        }

        private static readonly Dictionary<TokenType, int> operators = new Dictionary<TokenType, int>()  {
                { TokenType.Or, 0},
                { TokenType.And, 1},
                { TokenType.Equal, 2},
                { TokenType.NotEqual, 2},
                { TokenType.Greater, 2},
                { TokenType.GreaterEquals, 2},
                { TokenType.Lesser, 2},
                { TokenType.LesserEquals, 2},
                { TokenType.Plus, 3},
                { TokenType.Minus, 3},
                { TokenType.Multiply, 4},
                { TokenType.Divide, 4},
                { TokenType.Modulo, 4},
        };
        private ASTNode? ParseExpression(int minPrecedence = 0)
        {
            ASTNode? leftExpression = ParseSingleExpression();
            if (leftExpression == null) return null;

            while (operators.ContainsKey(Get().type_) && operators[Get().type_] >= minPrecedence)
            {
                TokenType opType = Get().type_;
                Consume();
                ASTNode? rightExpression = ParseExpression(operators[opType] + 1);
                if (rightExpression == null) return null;

                leftExpression = ConstructOperatorExpression(opType, leftExpression, rightExpression);
                if (leftExpression == null) return null;
            }
            return leftExpression;
        }

        private ASTNode? ParseSingleExpression()
        {
            if (Get().type_ == TokenType.Minus && Peek().type_ == TokenType.Integer)
            {
                return ParseInteger();
            }
            if (Get().type_ == TokenType.Minus && Peek().type_ == TokenType.Float)
            {
                return ParseFloat();
            }
            if (Get().type_ == TokenType.Minus)
            {
                return ParseNegate();
            }
            if (Get().type_ == TokenType.Integer)
            {
                return ParseInteger();
            }
            if (Get().type_ == TokenType.Float)
            {
                return ParseFloat();
            }
            if (Get().type_ == TokenType.Bool)
            {
                return ParseBool();
            }
            if (Get().type_ == TokenType.String)
            {
                return ParseString();
            }
            if (Get().type_ == TokenType.Identifier)
            {
                return ParseVariable();
            }
            if (Get().type_ == TokenType.Random)
            {
                return ParseRandom();
            }
            if (Get().type_ == TokenType.IntegerType)
            {
                return ParseCastInt();
            }
            if (Get().type_ == TokenType.FloatType)
            {
                return ParseCastFloat();
            }
            if (Get().type_ == TokenType.BoolType)
            {
                return ParseCastBool();
            }
            if (Get().type_ == TokenType.BracketOpen)
            {
                Consume();
                ASTNode? expression = ParseExpression();
                if (expression == null) return null;
                if(Get().type_ != TokenType.BracketClose)
                {
                    return ParseError("Expected Closing Bracket");
                }
                Consume();
                return expression;
            }
            return ParseError("Expected Expression");
        }
        private ASTNode? ParseNegate()
        {
            Consume();
            ASTNode? expression = ParseSingleExpression();
            if (expression == null) return null;
            return new ASTNode(ASTNodeType.Negate,0,[expression]);
        }
        private ASTNode? ParseInteger()
        {
            int value = 1;
            if (Get().type_ == TokenType.Minus)
            {
                value = -1;
                Consume();
            }
            value *= (int)Get().value_;
            Consume();
            return new ASTNode(ASTNodeType.Integer, value, []);
        }
        private ASTNode? ParseFloat()
        {
            float value = 1;
            if (Get().type_ == TokenType.Minus)
            {
                value = -1;
                Consume();
            }
            value *= (float)Get().value_;
            Consume();
            return new ASTNode(ASTNodeType.Float, value, []);
        }
        private ASTNode? ParseBool()
        {
            bool value = (bool)Get().value_;
            Consume();
            return new ASTNode(ASTNodeType.Bool, value, []);
        }
        private ASTNode? ParseString()
        {
            string value = (string)Get().value_;
            Consume();
            return new ASTNode(ASTNodeType.String, value, []);
        }
        private ASTNode? ParseVariable()
        {
            string identifier = (string)Get().value_;
            Consume();
            return new ASTNode(ASTNodeType.Variable, identifier, []);
        }
        private ASTNode? ParseRandom()
        {
            Consume();
            return new ASTNode(ASTNodeType.Random, 0, []);
        }
        private ASTNode? ParseCastInt()
        {
            Consume();
            ASTNode? expression = ParseSingleExpression();
            if (expression == null) return null;
            return new ASTNode(ASTNodeType.CastInt, 0, [expression]);
        }
        private ASTNode? ParseCastFloat()
        {
            Consume();
            ASTNode? expression = ParseSingleExpression();
            if (expression == null) return null;
            return new ASTNode(ASTNodeType.CastFloat, 0, [expression]);
        }
        private ASTNode? ParseCastBool()
        {
            Consume();
            ASTNode? expression = ParseSingleExpression();
            if (expression == null) return null;
            return new ASTNode(ASTNodeType.CastBool, 0, [expression]);
        }

        private ASTNode? ConstructOperatorExpression(TokenType type, ASTNode left, ASTNode right)
        {
            switch (type)
            {
                case TokenType.Plus: return new ASTNode(ASTNodeType.Plus,0,[left, right]);
                case TokenType.Minus: return new ASTNode(ASTNodeType.Minus, 0, [left, right]);
                case TokenType.Multiply: return new ASTNode(ASTNodeType.Multiply, 0, [left, right]);
                case TokenType.Divide: return new ASTNode(ASTNodeType.Divide, 0, [left, right]);
                case TokenType.Modulo: return new ASTNode(ASTNodeType.Modulo, 0, [left, right]);

                case TokenType.Equal: return new ASTNode(ASTNodeType.Equal, 0, [left, right]);
                case TokenType.NotEqual: return new ASTNode(ASTNodeType.NotEqual, 0, [left, right]);
                case TokenType.Greater: return new ASTNode(ASTNodeType.Greater, 0, [left, right]);
                case TokenType.GreaterEquals: return new ASTNode(ASTNodeType.GreaterEqual, 0, [left, right]);
                case TokenType.Lesser: return new ASTNode(ASTNodeType.Lesser, 0, [left, right]);
                case TokenType.LesserEquals: return new ASTNode(ASTNodeType.LesserEqual, 0, [left, right]);

                case TokenType.And: return new ASTNode(ASTNodeType.And, 0, [left, right]);
                case TokenType.Or: return new ASTNode(ASTNodeType.Or, 0, [left, right]);
            }
            return ParseError("Unknow Operator");
        }



        private void Consume(int depth = 1)
        {
            index += depth;
        }
        private Token Get()
        {
            if (index >= tokens_.Count) return new Token("", TokenType.Invalid);
            return tokens_[index];
        }
        private Token Peek(int depth = 1)
        {
            if (index + depth >= tokens_.Count) return new Token("", TokenType.Invalid);
            return tokens_[index+depth];
        }


        private ASTNode? ParseError(string error)
        {
            Console.WriteLine("Error Parsing: " + error);
            return null;
        }
    }
}
