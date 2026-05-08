using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex3
    {
        static void Main(string[] args)
        {
            int x, y; 
            Console.Write("Nhap x: ");
            x = int.Parse(Console.ReadLine());
            Console.Write("Nhap y: ");
            y = int.Parse(Console.ReadLine());
            if (x > 0 && y > 0) 
                Console.WriteLine("Quadrant 1");
            else if (x < 0 && y > 0)
                Console.WriteLine("Quadrant 2");
            else if (x < 0 && y < 0)
                Console.WriteLine("Quadrant 3");
            else if (x > 0 && y < 0)
                Console.WriteLine("Quadrant 4");
            else
                Console.WriteLine("Diem nam tren truc toan cuc");

        }
    }
}
