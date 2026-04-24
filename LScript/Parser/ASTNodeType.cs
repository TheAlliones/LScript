using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum ASTNodeType
    {
        Invalid, //
        Integer, //
        Plus, //
        Multiply, //
        Minus, //
        Divide, //
        Modulo, //
        Greater, 
        Smaller,
        Equal,
        NotEqual,
        GreaterEquals,
        SmallerEquals,
        Print, //
        If, //
        Block, //
        Def,
        Undef,
        Function,
        Assignment, //
        While, //
        Negate,
        Float,
        Bool,
        String,
        Variable,//
        Random //
    }
}
