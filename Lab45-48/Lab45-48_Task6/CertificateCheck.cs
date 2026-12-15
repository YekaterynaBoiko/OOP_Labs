using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public class CertificateCheck : AdmissionCheck
    {
        public override void Handle(Student student)
        {
            if (student.HasCertificate)
            {
                Console.WriteLine("Допущено: є довідка, пропуски не враховуються.");
                return;
            }

            Next(student);
        }
    }
}
