using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public class Program
    {
        public readonly uint[] instructions_;
        public readonly uint[] parameter_;
        public readonly object[] data_;

        public Program(uint[] instructions, uint[] parameter, object[] data)
        {
            instructions_ = instructions;
            parameter_ = parameter;
            data_ = data;
        }
    }
}
