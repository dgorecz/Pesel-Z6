using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Pesel.Models
{
    public class Wzorzec
    {
        private string? wzor;

        public bool IsANumber(string input)
        {
            input = input.Trim();
            char[] chars = input.ToCharArray();
            if (Char.IsDigit(chars[0])) { return true; }
            else { return false; }
        }
        public virtual bool AreAllNumbers(string input)
        {
            if(input == null) return false;
            else
            {
                input = input.Trim();
                char[] chars = input.ToCharArray();
                bool areNums = true;
                for (int c = 0; c < chars.Length-1; c++)
                {
                    if (!Char.IsDigit(chars[c])) { areNums = false; }
                }
                return areNums;
            }
            
        }
        public virtual bool Is11Long(string input)
        {
            if(input == null) { return false; }
            else
            {
                input = input.Trim();
                if (input.Length == 11) { return true; }
                else return false;
            }
                
        }

        public void setWzor(string input)
        {
            if(AreAllNumbers(input) && Is11Long(input))
            {
                wzor = input;
            }
        }
        public string getWzor() { return wzor; }

    }
}
