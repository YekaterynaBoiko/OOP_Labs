using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public class PaymentCheck : AdmissionCheck
    {
        public override void Handle(Student student)
        {
            if (!student.Paid)
            {
                Console.WriteLine("Не допущено: навчання не оплачено.");
                return;
            }

            Next(student);
        }
    }
}
