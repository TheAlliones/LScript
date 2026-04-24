using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public class VariableManager
    {
        private Dictionary<string, uint> varDic_;
        private Dictionary<uint, List<string>> scopeDic_;
        private uint counter_;
        private uint scopeDepth_;

        public VariableManager() 
        {
            varDic_ = new Dictionary<string, uint>();
            scopeDic_ = new Dictionary<uint, List<string>>();
            counter_ = 0;
            scopeDepth_ = 0;
        }

        public void AddVariable(string identifier)
        {
            varDic_[identifier] = counter_;
            counter_++;

            if(scopeDepth_ > 0)
            {
                scopeDic_[scopeDepth_].Add(identifier);
            }
        }

        public bool TryGetDepth(string identifier, out uint depth)
        {
            if(varDic_.TryGetValue((identifier), out uint d))
            {
                depth = counter_ - d;
                return true;
            }
            depth = 0;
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
