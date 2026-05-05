using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum ASTNodeType
    {
        Invalid,
        Data,
        Integer,
        Plus,
        Multiply,
        Minus,
        Divide,
        Modulo,
        Greater,
        Lesser,
        Equal,
        NotEqual,
        GreaterEqual,
        LesserEqual,
        And,
        Or,
        Print,
        Read,
        If,
        Block,
        Assignment,
        While,
        Negate,
        Float,
        Bool,
        Variable,
        Random,
        CastInt,
        CastFloat,
        CastBool,
        Def,
        Function,
        Return,
        String, // TODO: Reimplement String
    }
}
