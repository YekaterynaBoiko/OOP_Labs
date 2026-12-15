using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task1
{
    public class EnteringState : LockState
    {
        private string _enterdDigits = "";
        public override string Status => _enterdDigits;
        
        public override void EnterDigit(int digit)
        {
            if (digit != CombinationLock.GetExpectedDigit())
            {
                CombinationLock.SetState(new ErrorState());
                return;
            }

            _enterdDigits += digit.ToString();
            CombinationLock.NextDigit();

            if (CombinationLock.IsCombinationComplete())
                CombinationLock.SetState(new OpenState());
        }
    }
}
