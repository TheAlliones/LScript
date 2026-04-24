using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LScript
{
    public class ASTNode
    {
        public readonly ASTNodeType type_;
        public readonly object data_;
        public readonly ASTNode[]? children_;

        public ASTNode(ASTNodeType type, object data, ASTNode[]? children)
        {
            type_ = type;
            data_ = data;
            children_ = children;
        }


        public ASTNode GetChild(int index)
        {
            if(children_ == null)
            {
                Console.WriteLine("Error Parsing: Expected Child Of Node");
                return new ASTNode(ASTNodeType.Invalid,0,null);
            }
            if(index < children_.Length)
            {
                return children_[index];
            }
            return new ASTNode(ASTNodeType.Invalid, 0, null);
        }
    }
}
