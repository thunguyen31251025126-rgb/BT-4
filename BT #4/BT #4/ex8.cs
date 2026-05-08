using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex8
    { static void Main(string[] args)
        {
        int n;
        double sum = 0;
            Console.Write("Nhap n: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                sum += 1.0 / i;
                Console.Write("1/" + i);
                if (i < n)
                    Console.Write(" + ");
            }
            Console.WriteLine(" Tong = " + sum);

        }
    }
}
