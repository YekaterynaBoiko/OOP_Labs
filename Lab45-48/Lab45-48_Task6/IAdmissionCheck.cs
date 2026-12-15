using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task6
{
    public interface IAdmissionCheck
    {
        public IAdmissionCheck SetNext(IAdmissionCheck next);

        public void Handle(Student student);
    }
}