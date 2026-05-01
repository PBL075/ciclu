using System;
using System.Threading;

namespace ciclu
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Acceleram masina");
            Console.WriteLine("=================");

            for (int i = 0 ; i <= 200 ; i+= 10)
            {
                Console.WriteLine("Viteza : " + i);

                Thread.Sleep(600);

                if (i == 180)
                {
                    Console.WriteLine("Ati ajuns la limita! ");
                    break;
                }
               
                
                   
            }
        }
    }
}