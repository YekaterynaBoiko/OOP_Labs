using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task1
{
    public class OpenState : LockState
    {
        public override string Status => "Open";

        public override void EnterDigit(int digit)
        {
        }
    }
}
