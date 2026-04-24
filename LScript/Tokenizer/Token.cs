using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public class Token
    {
        public object value_;
        public TokenType type_;

        public Token(object value, TokenType type)
        {
            value_ = value;
            type_ = type;
        }
    }
}
