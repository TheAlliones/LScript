using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum DataType
    {
        Invalid,
        Int,
        Float,
        Bool,
        Void,
    }

    public class FunctionKeyComparer : IEqualityComparer<(string, DataType[])>
    {
        public bool Equals((string, DataType[]) x, (string, DataType[]) y)
        {
            return x.Item1 == y.Item1 && DataMatch(x.Item2, y.Item2);
        }
        private bool DataMatch(DataType[] x, DataType[] y)
        {
            if(x.Length != y.Length) return false;
            for(int i = 0; i < x.Length; i++)
            {
                if (x[i] != y[i]) return false;
            }
            return true;
        }

        public int GetHashCode([DisallowNull] (string, DataType[]) obj)
        {
            int hash = obj.Item1.GetHashCode();
            foreach (var t in obj.Item2)
                hash = HashCode.Combine(hash, t);
            return hash;
        }
    }

    public class DataManager
    {
        private Dictionary<string, (uint depth, DataType type)> varDic_;
        private Dictionary<uint, List<string>> scopeDic_;
        private Dictionary<(string n, DataType[] p), (uint p,DataType r)> functionDic_;
        private uint stackSize_;
        private uint scopeDepth_;

        public DataManager() 
        {
            varDic_ = new Dictionary<string, (uint depth, DataType type)>();
            scopeDic_ = new Dictionary<uint, List<string>>();
            functionDic_ = new Dictionary<(string n, DataType[] p), (uint p, DataType r)>(new FunctionKeyComparer());
            stackSize_ = 0;
            scopeDepth_ = 0;
        }

        public void AddVariable(string identifier, DataType type)
        {
            varDic_[identifier] = (stackSize_-1,type);

            if(scopeDepth_ > 0)
            {
                scopeDic_[scopeDepth_].Add(identifier);
            }
        }

        public void AddFunction(string identifier,DataType r, DataType[] p, uint instructionPosition)
        {
            functionDic_[(identifier, p)] = (instructionPosition,r);
        }

        public bool TryGetVariable(string identifier, out uint depth, out DataType type)
        {
            if(varDic_.TryGetValue(identifier, out (uint depth, DataType type) v))
            {
                depth = stackSize_ - v.depth;
                type = v.type;
                return true;
            }
            depth = 0;
            type = DataType.Int;
            return false;
        }
        public bool TryGetFunction(string identifier, DataType[] p, out (uint p, DataType r) instructionData)
        {
            if (functionDic_.TryGetValue((identifier, p), out instructionData))
            {
                return true;
            }
            return false;
        }

        public void Clear()
        {
            varDic_.Clear();
            scopeDic_.Clear();
            functionDic_.Clear();
            stackSize_ = 0;
            scopeDepth_ = 0;
        }

        public void IncreaseScope()
        {
            scopeDepth_++;
            scopeDic_.Add(scopeDepth_, new List<string>());
        }

        public uint DecreaseScope()
        {
            uint c = (uint)scopeDic_[scopeDepth_].Count;
            foreach (string identifier in scopeDic_[scopeDepth_])
            {
                varDic_.Remove(identifier);
            }
            scopeDic_.Remove(scopeDepth_);
            scopeDepth_--;
            return c;
        }
        public void IncreaseStack(uint i = 1)
        {
            //Console.WriteLine(stackSize_ + " + "  + i +" = " + (stackSize_+i));
            stackSize_ += i;
        }

        public void DecreaseStack(uint i = 1)
        {
            //Console.WriteLine(stackSize_ + " - " + i + " = " + (stackSize_ - i));
            stackSize_ -= i;
        }

        public uint GetStackSize()
        {
            return stackSize_;
        }
    }
}
