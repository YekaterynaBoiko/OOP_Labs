using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab41_44_Task3
{
    public interface IPerson
    {
        public int Age { get; set; }
        public string Drink();
        public string Drive();
        public string DrinkAndDrive();
    }
}
