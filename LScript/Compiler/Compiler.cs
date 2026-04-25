
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LScript
{
    public class Compiler
    {
        private List<uint> instructions_;
        private List<uint> parameter_;
        private List<uint> data_;

        private VariableManager variables_;

        public Compiler() 
        {
            instructions_ = new List<uint>();
            parameter_ = new List<uint>();
            data_ = new List<uint>();
            variables_ = new VariableManager();
        }

        public Program? Compile(List<ASTNode> nodes)
        {
            instructions_.Clear();
            parameter_.Clear();
            data_.Clear();
            variables_.Clear();
            foreach (ASTNode node in nodes)
            {
                if (!CompileStatement(node))
                {
                    return null;
                }
            }
            InstructionEnd();
            return new Program(CreateInstructionArray(), data_.ToArray());
        }

        private uint[] CreateInstructionArray()
        {
            uint[] instructions = new uint[instructions_.Count*2];
            for(int i = 0; i < instructions_.Count; i++)
            {
                instructions[i*2] = instructions_[i];
                instructions[i*2+1] = parameter_[i];
            }
            return instructions;
        }

        private bool CompileStatement(ASTNode node)
        {
            switch (node.type_)
            {
                case ASTNodeType.Block:
                    return CompileBlock(node);
                case ASTNodeType.Print:
                    return CompilePrintLine(node);
                case ASTNodeType.If:
                    return CompileIf(node);
                case ASTNodeType.While:
                    return CompileWhile(node);
                case ASTNodeType.Assignment:
                    return CompileAssignment(node);
            }
            return false;
        }
        private bool CompileBlock(ASTNode node)
        {
            bool compiled = true;
            if (node.children_ != null)
            {
                variables_.IncreaseScope();
                foreach (ASTNode statement in node.children_)
                {
                    compiled &= CompileStatement(statement);
                }
                uint count  = variables_.DecreaseScope();
                InstructionPopVar(count);
            }
            return compiled;
        }
        private bool CompilePrintLine(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType type);
            InstructionPrint(CreateOpCase(type,DataType.None));
            return compiled;
        }
        private bool CompileIf(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType type);
            int p = instructions_.Count;
            InstructionJumpIfNot(0);
            compiled &= CompileStatement(node.GetChild(1));
            parameter_[p] = (uint)instructions_.Count;
            return compiled;
        }
        private bool CompileWhile(ASTNode node)
        {
            int p = instructions_.Count;
            bool compiled = CompileExpression(node.GetChild(0), out DataType type);
            int b = instructions_.Count;
            InstructionJumpIfNot(0);
            compiled &= CompileStatement(node.GetChild(1));
            InstructionJump((uint) p);
            parameter_[b] = (uint)instructions_.Count;
            return compiled;
        }
        private bool CompileAssignment(ASTNode node)
        {
            string identifier = (string)node.data_;
            bool compiled = CompileExpression(node.GetChild(0), out DataType type);
            if (variables_.TryGet(identifier, out uint depth, out DataType typeVar))
            {
                if(type != typeVar)
                {
                    compiled = false;
                    Console.WriteLine("Error Compiling: Wrong Data Type For Assignment");
                }
                InstructionWriteVar(depth);
            }
            else
            {
                variables_.AddVariable(identifier,type);
                InstructionPushVar();
            }
            return compiled;
        }

        private bool CompileExpression(ASTNode node, out DataType type)
        {
            switch (node.type_)
            {
                case ASTNodeType.Variable:
                    return CompileVariable(node, out type);
                case ASTNodeType.Integer:
                    return CompileInteger(node, out type);
                case ASTNodeType.Float:
                    return CompileFloat(node, out type);
                case ASTNodeType.Bool:
                    return CompileBool(node, out type);
                case ASTNodeType.Plus:
                    return CompilePlus(node, out type);
                case ASTNodeType.Minus:
                    return CompileMinus(node, out type);
                case ASTNodeType.Multiply:
                    return CompileMultiply(node, out type);
                case ASTNodeType.Divide:
                    return CompileDivide(node, out type);
                case ASTNodeType.Modulo:
                    return CompileModulo(node, out type);
                case ASTNodeType.Negate:
                    return CompileNegate(node, out type);
                case ASTNodeType.Random:
                    return CompileRandom(node, out type);
            }
            type = DataType.Int;
            return false;
        }
        private bool CompileVariable(ASTNode node, out DataType type)
        {
            string identifier = (string)node.data_;
            if (variables_.TryGet(identifier, out uint depth, out type))
            {
                InstructionReadVar(depth);
            }
            else
            {
                Console.WriteLine("Error Compiling: Unknown Variable");
                return false;
            }
            return true;
        }
        private bool CompileInteger(ASTNode node, out DataType type)
        {
            InstructionLoadConst((int)node.data_);
            type = DataType.Int;
            return true;
        }
        private bool CompileFloat(ASTNode node, out DataType type)
        {
            InstructionLoadConst((float)node.data_);
            type = DataType.Float;
            return true;
        }
        private bool CompileBool(ASTNode node, out DataType type)
        {
            InstructionLoadConst((bool)node.data_);
            type = DataType.Bool;
            return true;
        }
        private bool CompilePlus(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &=  type != DataType.None;
            InstructionPlus(CreateOpCase(t1,t2));
            return compiled;
        }
        private bool CompileMinus(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.None;
            InstructionMinus(CreateOpCase(t1, t2));
            return compiled;
        }
        private bool CompileMultiply(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.None;
            InstructionMultiply(CreateOpCase(t1, t2));
            return compiled;
        }
        private bool CompileDivide(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.None;
            InstructionDivide(CreateOpCase(t1, t2));
            return compiled;
        }
        private bool CompileModulo(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.None;
            InstructionModulo(CreateOpCase(t1, t2));
            return compiled;
        }
        private bool CompileNegate(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0),out type);
            InstructionNegate(CreateOpCase(type,DataType.None));
            return compiled;
        }
        private bool CompileRandom(ASTNode node, out DataType type)
        {
            InstructionRandom(100);
            type = DataType.Int;
            return true;
        }

        private uint CreateOpCase(DataType a, DataType b)
        {
            ushort aS = (ushort)a;
            ushort bS = (ushort)b;
            return ((uint)bS << 16) | aS;
        }
        private DataType CreateMathResultType(DataType a, DataType b)
        {
            if ((a != DataType.Int && a != DataType.Float) || (b != DataType.Int && b != DataType.Float))
            {
                Console.WriteLine("Compilation Error: Invalid DataTypes For Math Operator");
                return DataType.None;
            }
            if (a == b) return a;
            return DataType.Float;
        }

        #region Instructions
        private void InstructionEnd()
        {
            instructions_.Add((uint)Instruction.End);
            parameter_.Add(0);
        }
        private void InstructionPushVar()
        {
            instructions_.Add((uint)Instruction.PushVar);
            parameter_.Add(0);
        }
        private void InstructionPopVar(uint count)
        {
            instructions_.Add((uint)Instruction.PopVar);
            parameter_.Add(count);
        }
        private void InstructionWriteVar(uint depth)
        {
            instructions_.Add((uint)Instruction.WriteVar);
            parameter_.Add(depth);
        }
        private void InstructionReadVar(uint depth)
        {
            instructions_.Add((uint)Instruction.ReadVar);
            parameter_.Add(depth);
        }
        private void InstructionJump(uint destination)
        {
            instructions_.Add((uint)Instruction.Jump);
            parameter_.Add(destination);
        }
        private void InstructionJumpIfNot(uint destination)
        {
            instructions_.Add((uint)Instruction.JumpIfNot);
            parameter_.Add(destination);
        }
        private void InstructionJumpStack()
        {
            instructions_.Add((uint)Instruction.JumpStack);
            parameter_.Add(0);
        }
        private void InstructionPtrOnStack()
        {
            instructions_.Add((uint)Instruction.PtrOnStack);
            parameter_.Add(0);
        }
        private void InstructionLoadConst(int c)
        {
            instructions_.Add((uint)Instruction.LoadConst);
            parameter_.Add((uint)data_.Count);
            data_.Add((uint)c);
        }
        private void InstructionLoadConst(float c)
        {
            instructions_.Add((uint)Instruction.LoadConst);
            parameter_.Add((uint)data_.Count);
            data_.Add(BitConverter.SingleToUInt32Bits(c));
        }
        private void InstructionLoadConst(bool c)
        {
            instructions_.Add((uint)Instruction.LoadConst);
            parameter_.Add((uint)data_.Count);
            data_.Add(c ? 1u : 0u);
        }
        private void InstructionPlus(uint opCase)
        {
            instructions_.Add((uint)Instruction.Plus);
            parameter_.Add(opCase);
        }
        private void InstructionMinus(uint opCase)
        {
            instructions_.Add((uint)Instruction.Minus);
            parameter_.Add(opCase);
        }
        private void InstructionMultiply(uint opCase)
        {
            instructions_.Add((uint)Instruction.Multiply);
            parameter_.Add(opCase);
        }
        private void InstructionDivide(uint opCase)
        {
            instructions_.Add((uint)Instruction.Divide);
            parameter_.Add(opCase);
        }
        private void InstructionModulo(uint opCase)
        {
            instructions_.Add((uint)Instruction.Modulo);
            parameter_.Add(opCase);
        }
        private void InstructionNegate(uint opCase)
        {
            instructions_.Add((uint)Instruction.Negate);
            parameter_.Add(opCase);
        }
        private void InstructionRandom(uint limit)
        {
            instructions_.Add((uint)Instruction.Random);
            parameter_.Add(limit);
        }
        private void InstructionPrint(uint opCase)
        {
            instructions_.Add((uint)Instruction.Print);
            parameter_.Add(opCase);
        }

        #endregion
    }
}
