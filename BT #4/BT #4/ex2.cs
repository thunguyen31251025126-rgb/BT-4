using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex2
    {
        static void Main(string[] args)
        {
            int a, b, c, max;
            Console.Write("Nhap so a: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Nhap so b: ");
            b = int.Parse(Console.ReadLine());
            Console.Write("Nhap so c: ");
            c = int.Parse(Console.ReadLine());
            max = a;    
            if (b > max)
                max = b;
            if (c > max)
                max = c;
            Console.WriteLine("So lon nhat la: " + max);


        }
    }
}
