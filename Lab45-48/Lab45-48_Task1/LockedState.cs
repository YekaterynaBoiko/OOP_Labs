using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task1
{
    public class LockedState : LockState
    {
        public override string Status => "Locked";

        public override void EnterDigit(int digit)
        {
            EnteringState enteringState = new();
            CombinationLock.SetState(enteringState);

            enteringState.EnterDigit(digit);
        }
    }
}