using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public abstract class AdmissionCheck : IAdmissionCheck
    {
        protected IAdmissionCheck NextCheck { get; set; }

        public IAdmissionCheck SetNext(IAdmissionCheck next)
        {
            NextCheck = next;
            return next;
        }

        public abstract void Handle(Student student);

        protected void Next(Student student)
        {
            if (NextCheck != null)
                NextCheck.Handle(student);

            else
                Console.WriteLine("Допущено до іспиту.");
        }
    }
}
