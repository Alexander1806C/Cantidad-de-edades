using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ages you want to enter");
            int Quantity=int.Parse(Console.ReadLine());

            int[] Age=new int[Quantity];

            for (int i=0;i<Age.Length;i++)
            {
                Console.WriteLine($"Enter Age {i+1}");
                Age[i]=int.Parse(Console.ReadLine());
            }
           

        }
    }
}
