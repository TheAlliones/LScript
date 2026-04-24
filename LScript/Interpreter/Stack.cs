using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public class Stack<T>
    {

        private T[] stack_;
        private uint stackPtr_;

        public Stack(int size) 
        {
            stackPtr_ = 0;
            stack_ = new T[size];
        }

        public void Push(T data)
        {
            stack_[stackPtr_] = data;
            stackPtr_++;
        }
        public T Pop()
        {
            T data = stack_[stackPtr_ - 1];
            stackPtr_--;
            return data;
        }
        public void Pop(uint count)
        {
            stackPtr_-= count;
        }
        public T Peek(uint depth = 1)
        {
            return stack_[stackPtr_ - depth];
        }
        public void PeekWrite(uint depth, T value)
        {
            stack_[stackPtr_ - depth] = value;
        }

        public void Reset()
        {
            stackPtr_ = 0;
        }


        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("[");
            for(int i = 0; i < stackPtr_; i++)
            {
                stringBuilder.Append(stack_[i]);
                if(i < stackPtr_ - 1)
                {
                    stringBuilder.Append(',');
                }
            }
            stringBuilder.Append("]");
            return stringBuilder.ToString();
        }
    }
}
