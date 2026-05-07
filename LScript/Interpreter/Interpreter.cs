using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum Instruction
    {
        End,
        StackPush,
        StackPop,
        StackRead,
        StackWrite,
        Jump,
        JumpIfNot,
        JumpStack,
        PlusI,
        PlusF,
        MinusI,
        MinusF,
        MultiplyI,
        MultiplyF,
        DivideI,
        DivideF,
        ModuloI,
        ModuloF,
        NegateI,
        NegateF,
        NegateB,
        EqualI,
        EqualF,
        NotEqualI,
        NotEqualF,
        GreaterI,
        GreaterF,
        GreaterEqualI,
        GreaterEqualF,
        LesserI,
        LesserF,
        LesserEqualI,
        LesserEqualF,
        AndB,
        OrB,
        IntF,
        IntB,
        FloatI,
        FloatB,
        BoolI,
        BoolF,
        Random,
        Read,
        PrintI,
        PrintF,
        PrintB,
    }


    public sealed class Interpreter
    {
        private uint[] instructions_ = [];

        private uint[] stack_;
        private uint stackPtr_;

        private Random random_;

        public Interpreter()
        {
            random_ = new Random();
            stack_ = new uint[1024];
            stackPtr_ = 0;
        }

        public void LoadProgram(uint[] instructions)
        {
            instructions_ = instructions;
            stackPtr_ = 0;
        }

        public void Run()
        {
            uint instructionPtr = 0;
            while (true)
            {
                //PrintStack();
                uint instruction = instructions_[instructionPtr*2];

                uint instructionParameter = instructions_[instructionPtr * 2+1];
                instructionPtr++;

                if (instruction == (uint)Instruction.End) break;

                switch (instruction)
                {
                    case (uint)Instruction.StackPush: StackPush(ref instructionParameter); break;
                    case (uint)Instruction.StackPop: StackPop(ref instructionParameter); break;
                    case (uint)Instruction.StackRead: StackRead(ref instructionParameter); break;
                    case (uint)Instruction.StackWrite: StackWrite(ref instructionParameter); break;
                    case (uint)Instruction.Jump: Jump(ref instructionPtr, ref instructionParameter); break;
                    case (uint)Instruction.JumpIfNot: JumpIfNot(ref instructionPtr, ref instructionParameter); break;
                    case (uint)Instruction.JumpStack: JumpStack(ref instructionPtr); break;
                    case (uint)Instruction.PlusI: PlusI(); break;
                    case (uint)Instruction.PlusF: PlusF(); break;
                    case (uint)Instruction.MinusI: MinusI(); break;
                    case (uint)Instruction.MinusF: MinusF(); break;
                    case (uint)Instruction.MultiplyI: MultiplyI(); break;
                    case (uint)Instruction.MultiplyF: MultiplyF(); break;
                    case (uint)Instruction.DivideI: DivideI(); break;
                    case (uint)Instruction.DivideF: DivideF(); break;
                    case (uint)Instruction.ModuloI: ModuloI(); break;
                    case (uint)Instruction.ModuloF: ModuloF(); break;
                    case (uint)Instruction.NegateI: NegateI(); break;
                    case (uint)Instruction.NegateF: NegateF(); break;
                    case (uint)Instruction.NegateB: NegateB(); break;
                    case (uint)Instruction.EqualI: EqualI(); break;
                    case (uint)Instruction.EqualF: EqualF(); break;
                    case (uint)Instruction.NotEqualI: NotEqualI(); break;
                    case (uint)Instruction.NotEqualF: NotEqualF(); break;
                    case (uint)Instruction.GreaterI: GreaterI(); break;
                    case (uint)Instruction.GreaterF: GreaterF(); break;
                    case (uint)Instruction.GreaterEqualI: GreaterEqualI(); break;
                    case (uint)Instruction.GreaterEqualF: GreaterEqualF(); break;
                    case (uint)Instruction.LesserI: LesserI(); break;
                    case (uint)Instruction.LesserF: LesserF(); break;
                    case (uint)Instruction.LesserEqualI: LesserEqualI(); break;
                    case (uint)Instruction.LesserEqualF: LesserEqualF(); break;
                    case (uint)Instruction.AndB: AndB(); break;
                    case (uint)Instruction.OrB: OrB(); break;
                    case (uint)Instruction.IntF: IntF(ref instructionParameter); break;
                    case (uint)Instruction.IntB: IntB(ref instructionParameter); break;
                    case (uint)Instruction.FloatI: FloatI(ref instructionParameter); break;
                    case (uint)Instruction.FloatB: FloatB(ref instructionParameter); break;
                    case (uint)Instruction.BoolI: BoolI(ref instructionParameter); break;
                    case (uint)Instruction.BoolF: BoolF(ref instructionParameter); break;
                    case (uint)Instruction.Random: Random(); break;
                    case (uint)Instruction.Read: Read(); break;
                    case (uint)Instruction.PrintI: PrintI(); break;
                    case (uint)Instruction.PrintF: PrintF(); break;
                    case (uint)Instruction.PrintB: PrintB(); break;

                }
            }
        }


        private void PrintStack()
        {
            Console.Write("[");
            for(int i = 0; i < stackPtr_; i++)
            {
                Console.Write(stack_[i]);
                if (i < stackPtr_ - 1)
                {
                    Console.Write(",");
                }
            }
            Console.WriteLine("]");
        }

        #region Instructions
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void StackPush(ref uint parameter)
        {
            Console.WriteLine(parameter);
            stack_[stackPtr_] = parameter;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void StackPop(ref uint parameter)
        {
            stackPtr_ -= parameter;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void StackRead(ref uint parameter)
        {
            stack_[stackPtr_] = stack_[stackPtr_ - parameter];
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void StackWrite(ref uint parameter)
        {
            uint value = stack_[stackPtr_ - 1];
            stack_[stackPtr_ - parameter] = value;
            stackPtr_--;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Jump(ref uint instruction, ref uint parameter)
        {
            instruction = parameter;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpIfNot(ref uint instruction, ref uint parameter)
        {
            stackPtr_--;
            uint v = stack_[stackPtr_];
            if(v == 0)
            {
                instruction = parameter;
            }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpStack(ref uint instruction)
        {
            stackPtr_--;
            instruction = stack_[stackPtr_];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PlusI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = (uint)(a+b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PlusF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);

            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(a + b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MinusI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = (uint)(a - b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MinusF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);

            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(a - b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MultiplyI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = (uint)(a * b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MultiplyF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);

            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(a * b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void DivideI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = (uint)(a / b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void DivideF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);

            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(a / b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ModuloI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = (uint)(a % b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ModuloF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);

            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(a % b);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateI()
        {
            stackPtr_--;
            int a = (int)stack_[stackPtr_];
            stack_[stackPtr_] = (uint)-a;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateF()
        {
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(-a);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateB()
        {
            stackPtr_--;
            uint a = stack_[stackPtr_];
            stack_[stackPtr_] = a == 0u ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EqualI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a == b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EqualF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a == b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NotEqualI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a != b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NotEqualF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a != b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a > b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a > b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterEqualI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a >= b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterEqualF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a >= b ? 1u : 0u;
            stackPtr_++;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a < b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a < b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserEqualI()
        {
            stackPtr_--;
            int b = (int)stack_[stackPtr_];
            stackPtr_--;
            int a = (int)stack_[stackPtr_];

            stack_[stackPtr_] = a <= b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserEqualF()
        {
            stackPtr_--;
            float b = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stackPtr_--;
            float a = BitConverter.UInt32BitsToSingle(stack_[stackPtr_]);
            stack_[stackPtr_] = a <= b ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void AndB()
        {
            stackPtr_--;
            uint b = stack_[stackPtr_];
            stackPtr_--;
            uint a = stack_[stackPtr_];
            stack_[stackPtr_] = a * b != 0u ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void OrB()
        {
            stackPtr_--;
            uint b = stack_[--stackPtr_];
            stackPtr_--;
            uint a = stack_[--stackPtr_];
            stack_[stackPtr_] = a + b != 0u ? 1u : 0u;
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void IntF(ref uint parameter)
        {
            stack_[stackPtr_ - (parameter+1)] = (uint)((int)BitConverter.UInt32BitsToSingle(stack_[stackPtr_ - (parameter + 1)]));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void IntB(ref uint parameter)
        {
            stack_[stackPtr_ - (parameter + 1)] = stack_[stackPtr_ - (parameter + 1)] == 0u ? (uint)0 : (uint)1;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void FloatI(ref uint parameter)
        {
            stack_[stackPtr_ - (parameter + 1)] = BitConverter.SingleToUInt32Bits((int)stack_[stackPtr_ - (parameter + 1)]);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void FloatB(ref uint parameter)
        { 
            stack_[stackPtr_ - (parameter + 1)] = stack_[stackPtr_ - (parameter + 1)] == 0u ? BitConverter.SingleToUInt32Bits(0) : BitConverter.SingleToUInt32Bits(1);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void BoolI(ref uint parameter)
        {
            stack_[stackPtr_ - (parameter + 1)] = (int)stack_[stackPtr_ - (parameter + 1)] == 0 ? 0u : 1u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void BoolF(ref uint parameter)
        {
            stack_[stackPtr_ - (parameter + 1)] = BitConverter.UInt32BitsToSingle(stack_[stackPtr_ - (parameter + 1)]) == 0.0 ? 0u : 1u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Random()
        {
            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits((float)random_.NextDouble());
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Read()
        {
            float value = 0;
            string? line = Console.ReadLine();
            if(line != null) float.TryParse(line, CultureInfo.InvariantCulture, out value);
            stack_[stackPtr_] = BitConverter.SingleToUInt32Bits(value);
            stackPtr_++;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintI()
        {
            stackPtr_--;
            Console.WriteLine((int)stack_[stackPtr_]);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintF()
        {
            stackPtr_--;
            Console.WriteLine(BitConverter.UInt32BitsToSingle(stack_[stackPtr_]).ToString("F", CultureInfo.InvariantCulture));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintB()
        {
            stackPtr_--;
            Console.WriteLine(stack_[stackPtr_] == 0u ? "false" : "true");
        }
        #endregion
    }
}
