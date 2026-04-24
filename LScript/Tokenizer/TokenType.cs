using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum TokenType
    {
        Invalid,
        Identifier,
        Assignment,
        Integer,
        Bool,
        Float,
        String,
        LineEnd,
        PrintLine,
        Plus,
        Minus,
        Multiply,
        Divide,
        Modulo,
        BracketOpen,
        BracketClose,
        If,
        While,
        CurlyOpen,
        CurlyClose,
        Def,
        Undef,
        Random,
        Equal,
        NotEqual,
        Greater,
        Smaller,
        GreaterEquals,
        SmallerEquals
    }
}
