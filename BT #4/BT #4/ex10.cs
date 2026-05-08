using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT__4
{
    internal class ex10
    {
        static void Main(string[] args)
        {
            int n;
            bool prime = true;
            Console.Write("Nhap n: ");
            n = int.Parse(Console.ReadLine());
           if (n < 2)
                prime = false;
           else
            {   for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0)
                    {
                        prime = false;
                        break;
                    }
                }
            }
           if (prime)
                Console.WriteLine(" so nguyen to: ");
            else
                Console.WriteLine("khong la so nguyen to");


        }
    }
}
