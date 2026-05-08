using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex5
    {
        static void Main(string[] args)
        {
           int sum=0, n;
            for (int i = 1; i <= 100; i++)
            {
                Console.Write("Nhap so thu " + i +":");
                n = int.Parse(Console.ReadLine());
                sum += n;
            }
            double avg = sum/10.0;
            Console.WriteLine("Tong 10 so la: " + sum);
            Console.WriteLine("Trung binh cong 10 so la: " + avg);
        }
    }
}
