using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konzol
{
    class Program
    {
        static void Main(string[] args)
        {
            Auto kocsi = new Auto("Toyota", "Corolla", 2015, 6.5, 152000);
            Auto masikkocsi = new Auto("Dacia", "Duster", 2017, 6.2, 237023);
            //Console.WriteLine(kocsi.Eletkor());
            //Console.WriteLine(kocsi.UzemanyagFelhasznalas());
            //Console.WriteLine(kocsi.AtlagFogyasztas_Kmre());
            kocsi.AdatKiiras();
            masikkocsi.AdatKiiras();
            Console.ReadKey();
        }
    }
}
