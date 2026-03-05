using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace GyakFaljkezel_PócsiGergő
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            string belek = "Szeretem a gyakorlati munkát!";
           File.WriteAllText("doga.txt", belek );
            Console.ReadKey();
        }   
    }
}
