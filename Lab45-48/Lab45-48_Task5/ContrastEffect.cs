using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task5
{
    public class ContrastEffect : IFilterEffect
    {
        private int _value;

        public ContrastEffect(int value)
        {
            _value = value;
        }

        public void Apply(UserPhoto userPhoto) => userPhoto.Contrast += _value;

        public void Revert(UserPhoto userPhoto) => userPhoto.Contrast -= _value;
    }
}
