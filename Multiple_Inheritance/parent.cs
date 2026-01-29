using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritance
{
    internal class parent:c1,c2
    {
        int id;
        string name;

        public void display()
        {
            Console.WriteLine("parent class"+ id, name);
        }
    }
}
