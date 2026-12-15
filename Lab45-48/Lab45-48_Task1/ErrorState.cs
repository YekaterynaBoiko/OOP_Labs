using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task1
{
    public class ErrorState : LockState
    {
        public override string Status => "Error";

        public override void EnterDigit(int digit)
        {
        }
    }
}