using System;
using Pesel.Models;

namespace Pesel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClassPesel pesel = new();

            pesel.setPesel("08220107114");
            if (pesel.isValidPesel(pesel.getPesel())) { Console.WriteLine("pesel jest poprawny"); }
            else { Console.WriteLine("pesel nie jest poprawny"); }

            pesel.GenderCheck(pesel.getPesel());
        }
    }
}