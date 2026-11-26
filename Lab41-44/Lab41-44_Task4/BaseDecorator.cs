using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab41_44_Task4
{
    public abstract class BaseDecorator : Lizard
    {
        protected Lizard _wrapper;

        public override int Age 
        {
            get => _wrapper.Age;
            set => _wrapper.Age = value;
        }

        public BaseDecorator(Lizard lizard)
        {
            _wrapper = lizard;
        }

        public override string Act()
        {
            return _wrapper.Act();
        }
    }
}