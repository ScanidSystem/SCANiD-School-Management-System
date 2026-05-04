using System;

namespace SMS.Helpers
{
    public class StringHelper
    {
        public static string checkAlphabetPrecedence(string first, string second)
        {
            string val = "";
            string[] alphabets = new string[26] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

            int firstindex = Array.FindIndex(alphabets, r => r == first);
            int secondindex = Array.FindIndex(alphabets, r => r == second);

            if (firstindex < secondindex)
            {
                val = first.ToString();
            }
            else if (secondindex < firstindex)
            {
                val = second.ToString();
            }
            else if (secondindex == firstindex)
            {
                val = first.ToString();
            }

            return val;


        }

    }
}
