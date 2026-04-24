using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum Instruction
    {
        End,
        PushVar,
        PopVar,
        WriteVar,
        ReadVar,
        Jump,
        JumpIfNot,
        JumpStack,
        PtrOnStack,
        LoadConst,
        Plus,
        Minus,
        Multiply,
        Divide,
        Modulo,
        Negate,
        Random,
        Print,
    }

    public class Interpreter
    {
        private Random random_;
        private Action[] instructionDefinitions_;

        private object[] data_ = [];

        private uint[] instructions_ = [];
        private uint[] parameter_ = [];
        private uint instructionPtr_ = 0;

        private Stack<uint> stack_;
        private Stack<object> dataStack_;
        private Stack<object> variableStack_;

        public Interpreter()
        {
            random_ = new Random();
            instructionDefinitions_ = new Action[]
            {
                End,
                PushVar,
                PopVar,
                WriteVar,
                ReadVar,
                Jump,
                JumpIfNot,
                JumpStack,
                PtrOnStack,
                LoadConst,
                Plus,
                Minus,
                Multiply,
                Divide,
                Modulo,
                Negate,
                Random,
                Print
            };
            stack_ = new Stack<uint>(256);
            dataStack_ = new Stack<object>(64);
            variableStack_ = new Stack<object>(64);
        }

        public void LoadProgram(Program program)
        {
            data_ = program.data_;
            instructions_ = program.instructions_;
            parameter_ = program.parameter_;
            instructionPtr_ = 0;
            stack_.Reset();
            dataStack_.Reset();
            variableStack_.Reset();
        }


        public void Run()
        {
            while (true)
            {
                instructionPtr_++;
                uint instruction = instructions_[instructionPtr_];
                if (instruction == (uint)Instruction.End) break;
                instructionDefinitions_[instruction]();
            }
        }
        

        #region Instructions
        private void End()
        {

        }
        private void PushVar()
        {
            variableStack_.Push(dataStack_.Pop());
        }
        private void PopVar()
        {
            variableStack_.Pop(parameter_[instructionPtr_]);
        }
        private void WriteVar()
        {
            variableStack_.PeekWrite(parameter_[instructionPtr_],dataStack_.Pop());
        }
        private void ReadVar()
        {
            dataStack_.Push(variableStack_.Peek(parameter_[instructionPtr_]));
        }
        private void Jump()
        {
            instructionPtr_ = parameter_[instructionPtr_] - 1;
        }
        private void JumpIfNot()
        {
            int v = (int)dataStack_.Pop();
            if(v == 0)
            {
                instructionPtr_ = parameter_[instructionPtr_] - 1;
            }
        }
        private void JumpStack()
        {
            instructionPtr_ = stack_.Pop();
        }
        private void PtrOnStack()
        {
            stack_.Push(instructionPtr_);
        }
        private void LoadConst()
        {
            uint dataAddress = parameter_[instructionPtr_];
            dataStack_.Push(data_[dataAddress]);
        }
        private void Plus()
        {
            int b = (int)dataStack_.Pop();
            int a = (int)dataStack_.Pop();
            dataStack_.Push(a+b);
        }
        private void Minus()
        {
            int b = (int)dataStack_.Pop();
            int a = (int)dataStack_.Pop();
            dataStack_.Push(a - b);
        }
        private void Multiply()
        {
            int b = (int)dataStack_.Pop();
            int a = (int)dataStack_.Pop();
            dataStack_.Push(a * b);
        }
        private void Divide()
        {
            int b = (int)dataStack_.Pop();
            int a = (int)dataStack_.Pop();
            dataStack_.Push(a / b);
        }
        private void Modulo()
        {
            int b = (int)dataStack_.Pop();
            int a = (int)dataStack_.Pop();
            dataStack_.Push(a % b);
        }
        private void Negate()
        {
            int a = (int)dataStack_.Pop();
            dataStack_.Push(-a);
        }
        private void Random()
        {
            dataStack_.Push(random_.Next(0, (int)parameter_[instructionPtr_]));
        }
        private void Print()
        {
            Console.WriteLine(dataStack_.Pop());
        }

        #endregion
    }
}
