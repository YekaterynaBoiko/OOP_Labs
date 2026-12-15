using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public class AttendanceCheck : AdmissionCheck
    {
        public override void Handle(Student student)
        {
            if (student.Attendance < 60)
            {
                Console.WriteLine("Не допущено: відвідування менше 60%.");
                return;
            }

            Next(student);
        }
    }
}
