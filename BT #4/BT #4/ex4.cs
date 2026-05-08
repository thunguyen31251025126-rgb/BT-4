using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex4
    {
        static void Main(string[] args)
        {
            int a, b, c;
            Console.Write("Nhap canh a: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Nhap canh b: ");
            b = int.Parse(Console.ReadLine());
            Console.Write("Nhap canh c: ");
            c = int.Parse(Console.ReadLine());
            if (a == b && b == c)
                Console.WriteLine("Tam giac deu");
            else if (a == b || b == c || a == c)
                Console.WriteLine("Tam giac can");
            else
                Console.WriteLine("Tam giac thuong");


        }
    }
}
