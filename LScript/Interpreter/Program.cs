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
        public readonly uint[] data_;

        public Program(uint[] instructions, uint[] data)
        {
            instructions_ = instructions;
            data_ = data;
        }
    }
}
