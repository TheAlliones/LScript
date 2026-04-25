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
        private const uint Op_Int = 1u;
        private const uint Op_Float = 2u;
        private const uint Op_Bool = 3u;
        private const uint Op_Int_Int = (Op_Int << 16) | Op_Int;
        private const uint Op_Int_Float = (Op_Float << 16) | Op_Int;
        private const uint Op_Float_Int = (Op_Int << 16) | Op_Float;
        private const uint Op_Float_Float = (Op_Float << 16) | Op_Float;

        private uint[] data_ = [];
        private uint[] instructions_ = [];

        private Stack<uint> stack_;
        private Stack<uint> variableStack_;

        private Random random_;

        public Interpreter()
        {
            random_ = new Random();
            stack_ = new Stack<uint>(256);
            variableStack_ = new Stack<uint>(64);
        }

        public void LoadProgram(Program program)
        {
            data_ = program.data_;
            instructions_ = program.instructions_;
            stack_.Reset();
            variableStack_.Reset();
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
                    case (uint)Instruction.Plus: Plus(ref instructionParameter); break;
                    case (uint)Instruction.Minus: Minus(ref instructionParameter); break;
                    case (uint)Instruction.Multiply: Multiply(ref instructionParameter); break;
                    case (uint)Instruction.Divide: Divide(ref instructionParameter); break;
                    case (uint)Instruction.Modulo: Modulo(ref instructionParameter); break;
                    case (uint)Instruction.Negate: Negate(ref instructionParameter); break;
                    case (uint)Instruction.Random: Random(ref instructionParameter); break;
                    case (uint)Instruction.Print: Print(ref instructionParameter); break;
                }
            }
        }

        #region Instructions
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PushVar(ref uint parameter)
        {
            variableStack_.Push(stack_.Pop());
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PopVar(ref uint parameter)
        {
            variableStack_.Pop(parameter);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void WriteVar(ref uint parameter)
        {
            variableStack_.PeekWrite(parameter, stack_.Pop());
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ReadVar(ref uint parameter)
        {
            stack_.Push(variableStack_.Peek(parameter));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Jump(ref uint instruction, ref uint parameter)
        {
            instruction = parameter;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpIfNot(ref uint instruction, ref uint parameter)
        {
            uint v = stack_.Pop();
            if(v == 0)
            {
                instruction = parameter;
            }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void JumpStack(ref uint instruction)
        {
            instruction = stack_.Pop();
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PtrOnStack(ref uint instruction)
        {
            stack_.Push(instruction);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LoadConst(ref uint parameter)
        {
            uint dataAddress = parameter;
            stack_.Push(data_[dataAddress]);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Plus(ref uint parameter)
        {
            uint b = stack_.Pop();
            uint a = stack_.Pop();

            uint r = 0;

            switch (parameter)
            {
                case Op_Int_Int:
                    {
                        r = (uint)((int)a + (int)b);
                        break;
                    }
                case Op_Int_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits((int)a + BitConverter.UInt32BitsToSingle(b));
                        break;
                        
                    }
                case Op_Float_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) + BitConverter.UInt32BitsToSingle(b));
                        break;
                    }
                case Op_Float_Int:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) + (int)b);
                        break;
                        
                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown Data Operator");
                        break;
                    }
            }
            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Minus(ref uint parameter)
        {
            uint b = stack_.Pop();
            uint a = stack_.Pop();

            uint r = 0;

            switch (parameter)
            {
                case Op_Int_Int:
                    {
                        r = (uint)((int)a - (int)b);
                        break;
                    }
                case Op_Int_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits((int)a - BitConverter.UInt32BitsToSingle(b));
                        break;

                    }
                case Op_Float_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) - BitConverter.UInt32BitsToSingle(b));
                        break;
                    }
                case Op_Float_Int:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) - (int)b);
                        break;

                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown Data Operator");
                        break;
                    }
            }
            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Multiply(ref uint parameter)
        {
            uint b = stack_.Pop();
            uint a = stack_.Pop();

            uint r = 0;

            switch (parameter)
            {
                case Op_Int_Int:
                    {
                        r = (uint)((int)a * (int)b);
                        break;
                    }
                case Op_Int_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits((int)a * BitConverter.UInt32BitsToSingle(b));
                        break;

                    }
                case Op_Float_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) * BitConverter.UInt32BitsToSingle(b));
                        break;
                    }
                case Op_Float_Int:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) * (int)b);
                        break;

                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown Data Operator");
                        break;
                    }
            }
            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Divide(ref uint parameter)
        {
            uint b = stack_.Pop();
            uint a = stack_.Pop();

            uint r = 0;

            switch (parameter)
            {
                case Op_Int_Int:
                    {
                        r = (uint)((int)a / (int)b);
                        break;
                    }
                case Op_Int_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits((int)a / BitConverter.UInt32BitsToSingle(b));
                        break;

                    }
                case Op_Float_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) / BitConverter.UInt32BitsToSingle(b));
                        break;
                    }
                case Op_Float_Int:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) / (int)b);
                        break;

                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown Data Operator");
                        break;
                    }
            }
            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Modulo(ref uint parameter)
        {
            uint b = stack_.Pop();
            uint a = stack_.Pop();

            uint r = 0;

            switch (parameter)
            {
                case Op_Int_Int:
                    {
                        r = (uint)((int)a % (int)b);
                        break;
                    }
                case Op_Int_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits((int)a % BitConverter.UInt32BitsToSingle(b));
                        break;

                    }
                case Op_Float_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) % BitConverter.UInt32BitsToSingle(b));
                        break;
                    }
                case Op_Float_Int:
                    {
                        r = BitConverter.SingleToUInt32Bits(BitConverter.UInt32BitsToSingle(a) % (int)b);
                        break;

                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown Data Operator");
                        break;
                    }
            }
            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Negate(ref uint parameter)
        {
            uint a = stack_.Pop();

            uint r = 0;
            switch (parameter)
            {
                case Op_Int:
                    {
                        r = (uint)(-(int)a);
                        break;
                    }
                case Op_Float:
                    {
                        r = BitConverter.SingleToUInt32Bits(-BitConverter.UInt32BitsToSingle(a));
                        break;
                    }
                case Op_Bool:
                    {
                        r = a > 0u ? 0u : 1u;
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Error: Unknown Data Operator");
                        break;
                    }
            }

            stack_.Push(r);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Random(ref uint parameter)
        {
            stack_.Push((uint)random_.Next(0, (int)parameter));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Print(ref uint parameter)
        {
            switch (parameter)
            {
                case Op_Int:
                    {
                        Console.WriteLine(((int)stack_.Pop()));
                        break;
                    }
                case Op_Float:
                    {
                        Console.WriteLine(BitConverter.UInt32BitsToSingle(stack_.Pop()).ToString("G", CultureInfo.InvariantCulture));
                        break;
                    }
                case Op_Bool:
                    {
                        Console.WriteLine(stack_.Pop()>0 ? "true" : "false"); 
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Runtime Error: Unknown String Conversion");
                        break;
                    }
            }

        }

        #endregion
    }
}
