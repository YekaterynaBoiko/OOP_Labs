using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task1
{
    public abstract class LockState
    {
        public abstract string Status { get; }

        protected CombinationLock CombinationLock; // замок

        public void SetCombinationLock(CombinationLock combinationLock)
        {
            CombinationLock = combinationLock;
        }

        public abstract void EnterDigit(int digit);
    }
}
