using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum DataType
    {
        None,
        Int,
        Float,
        Bool,
    }

    public class VariableManager
    {
        private Dictionary<string, (uint depth, DataType type)> varDic_;
        private Dictionary<uint, List<string>> scopeDic_;
        private uint counter_;
        private uint scopeDepth_;

        public VariableManager() 
        {
            varDic_ = new Dictionary<string, (uint depth, DataType type)>();
            scopeDic_ = new Dictionary<uint, List<string>>();
            counter_ = 0;
            scopeDepth_ = 0;
        }

        public void AddVariable(string identifier, DataType type)
        {
            varDic_[identifier] = (counter_,type);
            counter_++;

            if(scopeDepth_ > 0)
            {
                scopeDic_[scopeDepth_].Add(identifier);
            }
        }

        public bool TryGet(string identifier, out uint depth, out DataType type)
        {
            if(varDic_.TryGetValue((identifier), out (uint depth, DataType type) v))
            {
                depth = counter_ - v.depth;
                type = v.type;
                return true;
            }
            depth = 0;
            type = DataType.Int;
            return false;
        }

        public void Clear()
        {
            varDic_.Clear();
            scopeDic_.Clear();
            counter_ = 0;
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
            counter_ -= c;
            return c;
        }
    }
}
