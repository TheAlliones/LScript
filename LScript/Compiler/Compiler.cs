
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LScript
{
    public class Compiler
    {
        private List<uint> instructions_;
        private List<uint> parameter_;
        private DataManager dataManager_;

        public Compiler() 
        {
            instructions_ = new List<uint>();
            parameter_ = new List<uint>();
            dataManager_ = new DataManager();
        }

        public uint[]? Compile(List<ASTNode> nodes)
        {
            instructions_.Clear();
            parameter_.Clear();
            dataManager_.Clear();
            InstructionPushStack(2);
            InstructionJump(0);
            InstructionEnd();
            foreach (ASTNode node in nodes)
            {
                if (!CompileTopLevel(node))
                {
                    return null;
                }
            }
            if(!dataManager_.TryGetFunction("Main", [],out (uint p, DataType r) entryPoint))
            {
                Console.WriteLine("Error Compiling: No Entry Point Found");
                return null;
            } 
            if(entryPoint.r != DataType.Void)
            {
                Console.WriteLine("Error Compiling: Expected Entry Point To Be Void");
                return null;
            }
            parameter_[1] = entryPoint.p;
            return CreateInstructionArray();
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

        private bool CompileTopLevel(ASTNode node)
        {
            switch (node.type_)
            {
                case ASTNodeType.Def:
                    return CompileDef(node);
            }
            return false;
        }


        private bool CompileDef(ASTNode node)
        {
            uint startStackSize = dataManager_.GetStackSize();
            string identifier = (string)node.data_;
            DataType returnType = (DataType)node.GetChild(0).data_;
            DataType[] paramTypes = ((List<DataType>)node.GetChild(1).data_).ToArray();
            string[] paramIdents = ((List<string>)node.GetChild(2).data_).ToArray();
            if(dataManager_.TryGetFunction(identifier,paramTypes, out (uint p, DataType r) pos))
            {
                Console.WriteLine("Error Compiling: Function With Same Signatur Is Already Defined");
                return false;
            }
            dataManager_.AddFunction(identifier,returnType, paramTypes, (uint)instructions_.Count());
            bool compiled = true;
            dataManager_.IncreaseScope();
            dataManager_.IncreaseStack();
            uint stackSize = dataManager_.GetStackSize();
            for (int i = paramTypes.Length-1; i >= 0; i--)
            {
                dataManager_.IncreaseStack();
                dataManager_.AddVariable(paramIdents[i], paramTypes[i]);
            }
            for(int i = 3; i < node.children_.Length-1; i++)
            {
                compiled &= CompileStatement(node.GetChild(i));
            }
            if(returnType != DataType.Void)
            {
                uint s = dataManager_.GetStackSize() - stackSize;
                CompileReturn(node.GetChild(node.children_.Length - 1),returnType,s+3);
            }
            else
            {
                compiled &= CompileStatement(node.GetChild(node.children_.Length - 1));
            }
                uint count = dataManager_.DecreaseScope();
            InstructionPopStack(count);
            InstructionJumpStack();
            if(startStackSize != dataManager_.GetStackSize())
            {
                Console.WriteLine("Error Compiling: Mismatch In StackSizes For Defintion");
                compiled = false;
            }
            return compiled;
        }

        private bool CompileReturn(ASTNode node, DataType returnType, uint returnDepth)
        {
            if(node.type_ != ASTNodeType.Return)
            {
                Console.WriteLine("Error Compiling: Expected Return Statement For Definition");
                return false;
            }
            CompileExpression(node.GetChild(0), out DataType type);
            if(returnType != type)
            {
                Console.WriteLine("Error Compiling: Wrong Return Type For Defintion");
                return false;
            }
            InstructionWriteStack(returnDepth);
            return true;
        }

        private bool CompileFunctionCall(ASTNode node, out DataType t)
        {
            t = DataType.Invalid;
            bool compiled = true;
            List<DataType> p = new List<DataType>();
            InstructionPushStack(0);
            int b = instructions_.Count;
            InstructionPushStack(0);
            foreach (ASTNode expression in node.children_)
            {
                compiled &= CompileExpression(expression, out DataType d);
                p.Add(d);
            }
            if (!dataManager_.TryGetFunction((string)node.data_, p.ToArray(), out (uint p, DataType r) instructionData))
            {
                Console.WriteLine("Error Compiling: Unknow Function");
                return false;
            }
            t = instructionData.r;
            InstructionJump(instructionData.p);
            parameter_[b] = (uint)instructions_.Count;
            dataManager_.DecreaseStack();
            dataManager_.DecreaseStack((uint)node.children_.Length);
            return compiled;
        }

        private bool CompileStatement(ASTNode node)
        {
            switch (node.type_)
            {
                case ASTNodeType.Block:
                    return CompileBlock(node);
                case ASTNodeType.Function:
                    return CompileFunction(node);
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
            uint startStackSize = dataManager_.GetStackSize();
            if (node.children_ != null)
            {
                dataManager_.IncreaseScope();
                foreach (ASTNode statement in node.children_)
                {
                    compiled &= CompileStatement(statement);
                }
                uint count  = dataManager_.DecreaseScope();
                InstructionPopStack(count);
            }
            if (startStackSize != dataManager_.GetStackSize())
            {
                Console.WriteLine("Error Compiling: Mismatch In StackSizes For Block");
                compiled = false;
            }
            return compiled;
        }

        private bool CompileFunction(ASTNode node)
        {
            bool compiled = true;

            compiled &= CompileFunctionCall(node, out DataType type);
            InstructionPopStack(1);
            return compiled;
        }
        private bool CompilePrintLine(ASTNode node)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType type);
            InstructionPrint(type);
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
            if (dataManager_.TryGetVariable(identifier, out uint depth, out DataType typeVar))
            {
                if(type != typeVar)
                {
                    compiled = false;
                    Console.WriteLine("Error Compiling: Wrong Data Type For Assignment");
                }
                InstructionWriteStack(depth);
            }
            else
            {
                dataManager_.AddVariable(identifier,type);
            }
            return compiled;
        }

        private bool CompileExpression(ASTNode node, out DataType type)
        {
            switch (node.type_)
            {
                case ASTNodeType.Function:
                    return CompileFunction(node, out type);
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
                case ASTNodeType.Equal:
                    return CompileEqual(node, out type);
                case ASTNodeType.NotEqual:
                    return CompileNotEqual(node, out type);
                case ASTNodeType.Greater:
                    return CompileGreater(node, out type);
                case ASTNodeType.GreaterEqual:
                    return CompileGreaterEqual(node, out type);
                case ASTNodeType.Lesser:
                    return CompileLesser(node, out type);
                case ASTNodeType.LesserEqual:
                    return CompileLesserEqual(node, out type);
                case ASTNodeType.And:
                    return CompileAnd(node, out type);
                case ASTNodeType.Or:
                    return CompileOr(node, out type);
                case ASTNodeType.CastInt:
                    return CompileCastInt(node, out type);
                case ASTNodeType.CastFloat:
                    return CompileCastFloat(node, out type);
                case ASTNodeType.CastBool:
                    return CompileCastBool(node, out type);
                case ASTNodeType.Random:
                    return CompileRandom(node, out type);
                case ASTNodeType.Read:
                    return CompileRead(node, out type);
            }
            type = DataType.Int;
            return false;
        }
        private bool CompileFunction(ASTNode node, out DataType type)
        {
            bool compiled = true;

            compiled &= CompileFunctionCall(node, out type);

            if (type == DataType.Void)
            {
                Console.WriteLine("Error Compiling: Void Function Used As Expression");
                return false;
            }
            return compiled;
        }

        private bool CompileVariable(ASTNode node, out DataType type)
        {
            string identifier = (string)node.data_;
            if (dataManager_.TryGetVariable(identifier, out uint depth, out type))
            {
                InstructionReadStack(depth);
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
            InstructionPushStack((int)node.data_);
            type = DataType.Int;
            return true;
        }
        private bool CompileFloat(ASTNode node, out DataType type)
        {
            InstructionPushStack((float)node.data_);
            type = DataType.Float;
            return true;
        }
        private bool CompileBool(ASTNode node, out DataType type)
        {
            InstructionPushStack((bool)node.data_);
            type = DataType.Bool;
            return true;
        }
        private bool CompilePlus(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &=  type != DataType.Invalid;
            if(t1 == t2)
            {
                InstructionPlus(t1);
                return compiled;
            }
            if(t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionPlus(DataType.Float);
            return compiled;
        }
        private bool CompileMinus(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.Invalid;
            if (t1 == t2)
            {
                InstructionMinus(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionMinus(DataType.Float);
            return compiled;
        }
        private bool CompileMultiply(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.Invalid;
            if (t1 == t2)
            {
                InstructionMultiply(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionMultiply(DataType.Float);
            return compiled;
        }
        private bool CompileDivide(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.Invalid;
            if (t1 == t2)
            {
                InstructionDivide(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionDivide(DataType.Float);
            return compiled;
        }
        private bool CompileModulo(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            type = CreateMathResultType(t1, t2);
            compiled &= type != DataType.Invalid;
            if (t1 == t2)
            {
                InstructionModulo(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionModulo(DataType.Float);
            return compiled;
        }
        private bool CompileNegate(ASTNode node, out DataType type)
        {
            bool compiled = CompileExpression(node.GetChild(0),out type);
            InstructionNegate(type);
            return compiled;
        }
        private bool CompileEqual(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionEqual(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionEqual(DataType.Float);
            return compiled;
        }
        private bool CompileNotEqual(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionNotEqual(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionNotEqual(DataType.Float);
            return compiled;
        }
        private bool CompileGreater(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionGreater(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionGreater(DataType.Float);
            return compiled;
        }
        private bool CompileGreaterEqual(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionGreaterEqual(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionGreaterEqual(DataType.Float);
            return compiled;
        }
        private bool CompileLesser(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionLesser(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionLesser(DataType.Float);
            return compiled;
        }
        private bool CompileLesserEqual(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (!TypeIsNumber(t1, t2))
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Invalid DataTypes For Logic Operator");
            }
            if (t1 == t2)
            {
                InstructionLesserEqual(t1);
                return compiled;
            }
            if (t1 != DataType.Float)
            {
                InstructionCastFloat(t1, 1);
            }
            if (t2 != DataType.Float)
            {
                InstructionCastFloat(t2, 0);
            }
            InstructionLesserEqual(DataType.Float);
            return compiled;
        }
        private bool CompileAnd(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if (t1 != DataType.Bool || t2 != DataType.Bool)
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Expected Bool Values For Logic Operator");
            }
            InstructionAnd();
            return compiled;
        }
        private bool CompileOr(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType t1);
            compiled &= CompileExpression(node.GetChild(1), out DataType t2);
            if(t1 != DataType.Bool || t2 != DataType.Bool)
            {
                compiled = false;
                Console.WriteLine("Compilation Error: Expected Bool Values For Logic Operator");
            }
            InstructionOr();
            return compiled;
        }
        private bool CompileCastInt(ASTNode node, out DataType type)
        {
            type = DataType.Int;
            bool compiled = CompileExpression(node.GetChild(0), out DataType etype);
            if(etype == DataType.Int) return compiled;
            InstructionCastInt(etype, 0);
            return compiled;
        }
        private bool CompileCastFloat(ASTNode node, out DataType type)
        {
            type = DataType.Float;
            bool compiled = CompileExpression(node.GetChild(0), out DataType etype);
            if (etype == DataType.Float) return compiled;
            InstructionCastFloat(etype, 0);
            return compiled;
        }
        private bool CompileCastBool(ASTNode node, out DataType type)
        {
            type = DataType.Bool;
            bool compiled = CompileExpression(node.GetChild(0), out DataType etype);
            if (etype == DataType.Bool) return compiled;
            InstructionCastBool(etype, 0);
            return compiled;
        }
        private bool CompileRandom(ASTNode node, out DataType type)
        {
            InstructionRandom();
            type = DataType.Float;
            return true;
        }
        private bool CompileRead(ASTNode node, out DataType type)
        {
            InstructionRead();
            type = DataType.Float;
            return true;
        }

        private DataType CreateMathResultType(DataType a, DataType b)
        {
            if ((a != DataType.Int && a != DataType.Float) || (b != DataType.Int && b != DataType.Float))
            {
                Console.WriteLine("Compilation Error: Invalid DataTypes For Math Operator");
                return DataType.Invalid;
            }
            if (a == b) return a;
            return DataType.Float;
        }
        private bool TypeIsNumber(DataType a, DataType b)
        {
            return (a == DataType.Int || a == DataType.Float)&& (b == DataType.Int || b == DataType.Float);
        }

        #region Instructions
        private void InstructionEnd()
        {
            instructions_.Add((uint)Instruction.End);
            parameter_.Add(0);
        }
        private void InstructionPushStack(int value)
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.StackPush);
            parameter_.Add((uint)value);
        }
        private void InstructionPushStack(float c)
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.StackPush);
            parameter_.Add(BitConverter.SingleToUInt32Bits(c));
        }
        private void InstructionPushStack(bool c)
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.StackPush);
            parameter_.Add(c ? 1u : 0u);
        }
        private void InstructionPopStack(uint count)
        {
            dataManager_.DecreaseStack(count);
            instructions_.Add((uint)Instruction.StackPop);
            parameter_.Add(count);
        }
        private void InstructionReadStack(uint depth)
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.StackRead);
            parameter_.Add(depth);
        }
        private void InstructionWriteStack(uint depth)
        {
            dataManager_.DecreaseStack();
            instructions_.Add((uint)Instruction.StackWrite);
            parameter_.Add(depth);
        }
        private void InstructionJump(uint destination)
        {
            instructions_.Add((uint)Instruction.Jump);
            parameter_.Add(destination);
        }
        private void InstructionJumpIfNot(uint destination)
        {
            dataManager_.DecreaseStack();
            instructions_.Add((uint)Instruction.JumpIfNot);
            parameter_.Add(destination);
        }
        private void InstructionJumpStack()
        {
            dataManager_.DecreaseStack();
            instructions_.Add((uint)Instruction.JumpStack);
            parameter_.Add(0);
        }
        private void InstructionPlus(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.PlusI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.PlusF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionMinus(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.MinusI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.MinusF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionMultiply(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.MultiplyI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.MultiplyF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionDivide(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.DivideI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.DivideF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionModulo(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.ModuloI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.ModuloF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionNegate(DataType type)
        {
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.NegateI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.NegateF);
                    parameter_.Add(0);
                    return;
                case DataType.Bool:
                    instructions_.Add((uint)Instruction.NegateB);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionEqual(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.EqualI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.EqualF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionNotEqual(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.NotEqualI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.NotEqualF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionGreater(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.GreaterI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.GreaterF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionGreaterEqual(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.GreaterEqualI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.GreaterEqualF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionLesser(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.LesserI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.LesserF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionLesserEqual(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.LesserEqualI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.LesserF);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Operator");
        }
        private void InstructionAnd()
        {
            dataManager_.DecreaseStack();
            instructions_.Add((uint)Instruction.AndB);
            parameter_.Add(0);
        }
        private void InstructionOr()
        {
            dataManager_.DecreaseStack();
            instructions_.Add((uint)Instruction.OrB);
            parameter_.Add(0);
        }
        private void InstructionCastInt(DataType type, uint depth)
        {
            switch (type)
            {
                case DataType.Float:
                    instructions_.Add((uint)Instruction.IntF);
                    parameter_.Add(depth);
                    return;
                case DataType.Bool:
                    instructions_.Add((uint)Instruction.IntB);
                    parameter_.Add(depth);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Cast");
        }
        private void InstructionCastFloat(DataType type, uint depth)
        {
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.FloatI);
                    parameter_.Add(depth);
                    return;
                case DataType.Bool:
                    instructions_.Add((uint)Instruction.FloatB);
                    parameter_.Add(depth);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Cast");
        }
        private void InstructionCastBool(DataType type, uint depth)
        {
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.BoolI);
                    parameter_.Add(depth);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.BoolF);
                    parameter_.Add(depth);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Cast");
        }
        private void InstructionRandom()
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.Random);
            parameter_.Add(0);
        }
        private void InstructionRead()
        {
            dataManager_.IncreaseStack();
            instructions_.Add((uint)Instruction.Read);
            parameter_.Add(0);
        }
        private void InstructionPrint(DataType type)
        {
            dataManager_.DecreaseStack();
            switch (type)
            {
                case DataType.Int:
                    instructions_.Add((uint)Instruction.PrintI);
                    parameter_.Add(0);
                    return;
                case DataType.Float:
                    instructions_.Add((uint)Instruction.PrintF);
                    parameter_.Add(0);
                    return;
                case DataType.Bool:
                    instructions_.Add((uint)Instruction.PrintB);
                    parameter_.Add(0);
                    return;
            }
            Console.WriteLine("Error Compiling: Wrong Data Types For Print");
        }

        #endregion
    }
}
