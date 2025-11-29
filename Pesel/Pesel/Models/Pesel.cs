using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pesel.Models
{
    public sealed class ClassPesel : Wzorzec
    {
        private string ? pesel;

        public override bool AreAllNumbers(string input)
        {
            return base.AreAllNumbers(input);
            throw new ArgumentException("nie może być nic poza cyframi");
        }
        public override bool Is11Long(string input)
        {
            return base.Is11Long(input);
            throw new ArgumentOutOfRangeException("pesel musi zawierać dokładnie 11 znaków");
        }
        
        public bool isValidPesel(string input)
        {
            if(Is11Long(input) && AreAllNumbers(input))
            {
                char[] chars = input.ToCharArray();
                int sum = 0;
                int rest = 0;
                sum += chars[0] * 1;
                sum += chars[1] * 3;
                sum += chars[2] * 7;
                sum += chars[3] * 9;
                sum += chars[4] * 1;
                sum += chars[5] * 3;
                sum += chars[6] * 7;
                sum += chars[7] * 9;
                sum += chars[8] * 1;
                sum += chars[9] * 3;
                if(sum % 10 != 0) 
                {
                    rest = 10 - (sum % 10);
                }

                if(rest == chars[10]) { return true; }
                else { return false; }
            }
            else return false;
        }
        public void GenderCheck(string input)
        {
            if (isValidPesel(input))
            {
                char[] chars = input.ToCharArray();
                if (int.Parse(chars[9].ToString()) % 2 == 0) { Console.WriteLine("Kobieta"); }
                else { Console.WriteLine("Mężczyzna"); }
            }
        }

        public void setPesel(string input)
        {
            base.setWzor(input);
        }
        public string getPesel()
        {
            return pesel;
        }
    }
}
