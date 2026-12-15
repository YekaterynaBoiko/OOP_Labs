using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task5
{
    public interface IFilterEffect
    {
        void Apply(UserPhoto userPhoto); // застосувати
        void Revert(UserPhoto userPhoto); // відмінити команду
    }
}
