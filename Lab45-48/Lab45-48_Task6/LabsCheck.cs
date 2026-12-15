using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public class LabsCheck : AdmissionCheck
    {
        public override void Handle(Student student)
        {
            if (student.LabsDone < 5)
            {
                Console.WriteLine("Не допущено: здано не всі лабораторні.");
                return;
            }

            Next(student);
        }
    }
}
