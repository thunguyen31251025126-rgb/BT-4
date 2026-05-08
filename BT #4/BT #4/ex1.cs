using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex1
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Nhap so: ");
            n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
                Console.WriteLine("So chan");
            else
                Console.WriteLine("So le");
        }
    }
}
}
