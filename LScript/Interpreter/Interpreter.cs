using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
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
        PlusF,
        PlusI,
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
        PrintI,
        PrintF,
        PrintB,
    }

    public sealed class Interpreter
    {
        private uint[] data_ = [];
        private uint[] instructions_ = [];

        private uint[] stack_;
        private uint stackPtr_;
        private uint[] variableStack_;
        private uint variableStackPtr_;

        private Random random_;

        public Interpreter()
        {
            random_ = new Random();
            stack_ = new uint[256];
            stackPtr_ = 0;
            variableStack_ = new uint[64];
            variableStackPtr_ = 0;
        }

        public void LoadProgram(Program program)
        {
            data_ = program.data_;
            instructions_ = program.instructions_;
            stackPtr_ = 0;
            variableStackPtr_ = 0;
        }

        public void Run()
        {
            uint instructionPtr = 0;
            while (true)
            {
                uint instruction = instructions_[instructionPtr*2];
                uint instructionParameter = instructions_[instructionPtr * 2+1];
                instructionPtr++;

                if (instruction == (uint)Instruction.End) break;

                switch (instruction)
                {
                    case (uint)Instruction.PushVar: PushVar(ref instructionParameter); break;
                    case (uint)Instruction.PopVar: PopVar(ref instructionParameter); break;
                    case (uint)Instruction.WriteVar: WriteVar(ref instructionParameter); break;
                    case (uint)Instruction.ReadVar: ReadVar(ref instructionParameter); break;
                    case (uint)Instruction.Jump: Jump(ref instructionPtr, ref instructionParameter); break;
                    case (uint)Instruction.JumpIfNot: JumpIfNot(ref instructionPtr, ref instructionParameter); break;
                    case (uint)Instruction.JumpStack: JumpStack(ref instructionPtr); break;
                    case (uint)Instruction.PtrOnStack: PtrOnStack(ref instructionPtr); break;
                    case (uint)Instruction.LoadConst: LoadConst(ref instructionParameter); break;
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
                    case (uint)Instruction.PrintI: PrintI(); break;
                    case (uint)Instruction.PrintF: PrintF(); break;
                    case (uint)Instruction.PrintB: PrintB(); break;

                }
            }
        }


        #region Instructions
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PushVar(ref uint parameter)
        {
            variableStack_[variableStackPtr_++] = stack_[--stackPtr_];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PopVar(ref uint parameter)
        {
            variableStackPtr_ -= parameter;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void WriteVar(ref uint parameter)
        {
            variableStack_[variableStackPtr_ - parameter] = stack_[--stackPtr_];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ReadVar(ref uint parameter)
        {
            stack_[stackPtr_++] = variableStack_[variableStackPtr_-parameter];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Jump(ref uint instruction, ref uint parameter)
        {
            instruction = parameter;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpIfNot(ref uint instruction, ref uint parameter)
        {
            uint v = stack_[--stackPtr_];
            if(v == 0)
            {
                instruction = parameter;
            }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpStack(ref uint instruction)
        {
            instruction = stack_[--stackPtr_];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PtrOnStack(ref uint instruction)
        {
            stack_[stackPtr_++] = instruction;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LoadConst(ref uint parameter)
        {
            uint dataAddress = parameter;
            stack_[stackPtr_++] = data_[dataAddress];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PlusI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = (uint)(a+b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PlusF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);

            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(a + b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MinusI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = (uint)(a - b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MinusF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);

            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(a - b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MultiplyI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = (uint)(a * b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void MultiplyF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);

            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(a * b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void DivideI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = (uint)(a / b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void DivideF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);

            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(a / b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ModuloI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = (uint)(a % b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ModuloF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);

            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(a % b);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateI()
        {
            int a = (int)stack_[--stackPtr_];
            stack_[stackPtr_++] = (uint)-a;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateF()
        {
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits(-a);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NegateB()
        {
            uint a = stack_[--stackPtr_];
            stack_[stackPtr_++] = a == 0u ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EqualI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a == b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EqualF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a == b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NotEqualI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a != b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NotEqualF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a != b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a > b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a > b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterEqualI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a >= b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GreaterEqualF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a >= b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a < b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a < b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserEqualI()
        {
            int b = (int)stack_[--stackPtr_];
            int a = (int)stack_[--stackPtr_];

            stack_[stackPtr_++] = a <= b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LesserEqualF()
        {
            float b = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            float a = BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]);
            stack_[stackPtr_++] = a <= b ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void AndB()
        {
            uint b = stack_[--stackPtr_];
            uint a = stack_[--stackPtr_];
            stack_[stackPtr_++] = a * b != 0u ? 1u : 0u;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void OrB()
        {
            uint b = stack_[--stackPtr_];
            uint a = stack_[--stackPtr_];
            stack_[stackPtr_++] = a + b != 0u ? 1u : 0u;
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
            stack_[stackPtr_++] = BitConverter.SingleToUInt32Bits((float)random_.NextDouble());
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintI()
        {
            Console.WriteLine((int)stack_[--stackPtr_]);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintF()
        {
            Console.WriteLine(BitConverter.UInt32BitsToSingle(stack_[--stackPtr_]).ToString("F", CultureInfo.InvariantCulture));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PrintB()
        {
            Console.WriteLine(stack_[--stackPtr_] == 0u ? "false" : "true");
        }
        #endregion
    }
}
