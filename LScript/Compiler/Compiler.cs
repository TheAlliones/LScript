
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
        private List<object> data_;

        private VariableManager variables_;

        public Compiler() 
        {
            instructions_ = new List<uint>();
            parameter_ = new List<uint>();
            data_ = new List<object>();
            variables_ = new VariableManager();
        }

        public Program? Compile(List<ASTNode> nodes)
        {
            instructions_.Clear();
            parameter_.Clear();
            data_.Clear();
            variables_.Clear();
            InstructionBegin();
            foreach (ASTNode node in nodes)
            {
                if (!CompileStatement(node))
                {
                    return null;
                }
            }
            InstructionEnd();
            return new Program(instructions_.ToArray(),parameter_.ToArray(),data_.ToArray());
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
            bool compiled = CompileExpression(node.GetChild(0));
            InstructionPrint();
            return compiled;
        }
        private bool CompileIf(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            int p = instructions_.Count;
            InstructionJumpIfNot(0);
            compiled &= CompileStatement(node.GetChild(1));
            parameter_[p] = (uint)instructions_.Count;
            return compiled;
        }
        private bool CompileWhile(ASTNode node)
        {
            int p = instructions_.Count;
            bool compiled = CompileExpression(node.GetChild(0));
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
            bool compiled = CompileExpression(node.GetChild(0));
            if (variables_.TryGetDepth(identifier, out uint depth))
            {
                InstructionWriteVar(depth);
            }
            else
            {
                variables_.AddVariable(identifier);
                InstructionPushVar();
            }
            return compiled;
        }

        private bool CompileExpression(ASTNode node)
        {
            switch (node.type_)
            {
                case ASTNodeType.Variable:
                    return CompileVariable(node);
                case ASTNodeType.Integer:
                    return CompileInteger(node);
                case ASTNodeType.Plus:
                    return CompilePlus(node);
                case ASTNodeType.Minus:
                    return CompileMinus(node);
                case ASTNodeType.Multiply:
                    return CompileMultiply(node);
                case ASTNodeType.Divide:
                    return CompileDivide(node);
                case ASTNodeType.Modulo:
                    return CompileModulo(node);
                case ASTNodeType.Negate:
                    return CompileNegate(node);
                case ASTNodeType.Random:
                    return CompileRandom(node);
            }
            return false;
        }
        private bool CompileVariable(ASTNode node)
        {
            string identifier = (string)node.data_;
            if (variables_.TryGetDepth(identifier, out uint depth))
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
        private bool CompileInteger(ASTNode node)
        {
            InstructionLoadConst(node.data_);
            return true;
        }
        private bool CompilePlus(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            compiled &= CompileExpression(node.GetChild(1));
            InstructionPlus();
            return compiled;
        }
        private bool CompileMinus(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            compiled &= CompileExpression(node.GetChild(1));
            InstructionMinus();
            return compiled;
        }
        private bool CompileMultiply(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            compiled &= CompileExpression(node.GetChild(1));
            InstructionMultiply();
            return compiled;
        }
        private bool CompileDivide(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            compiled &= CompileExpression(node.GetChild(1));
            InstructionDivide();
            return compiled;
        }
        private bool CompileModulo(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            compiled &= CompileExpression(node.GetChild(1));
            InstructionModulo();
            return compiled;
        }
        private bool CompileNegate(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0));
            InstructionNegate();
            return compiled;
        }
        private bool CompileRandom(ASTNode node)
        {
            InstructionRandom(100);
            return true;
        }

        #region Instructions
        private void InstructionBegin()
        {
            instructions_.Add((uint)Instruction.End); 
            parameter_.Add(0);
        }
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
        private void InstructionLoadConst(object c)
        {
            instructions_.Add((uint)Instruction.LoadConst);
            parameter_.Add((uint)data_.Count);
            data_.Add(c);
        }
        private void InstructionPlus()
        {
            instructions_.Add((uint)Instruction.Plus);
            parameter_.Add(0);
        }
        private void InstructionMinus()
        {
            instructions_.Add((uint)Instruction.Minus);
            parameter_.Add(0);
        }
        private void InstructionMultiply()
        {
            instructions_.Add((uint)Instruction.Multiply);
            parameter_.Add(0);
        }
        private void InstructionDivide()
        {
            instructions_.Add((uint)Instruction.Divide);
            parameter_.Add(0);
        }
        private void InstructionModulo()
        {
            instructions_.Add((uint)Instruction.Modulo);
            parameter_.Add(0);
        }
        private void InstructionNegate()
        {
            instructions_.Add((uint)Instruction.Negate);
            parameter_.Add(0);
        }
        private void InstructionRandom(uint limit)
        {
            instructions_.Add((uint)Instruction.Random);
            parameter_.Add(limit);
        }
        private void InstructionPrint()
        {
            instructions_.Add((uint)Instruction.Print);
            parameter_.Add(0);
        }

        #endregion
    }
}
