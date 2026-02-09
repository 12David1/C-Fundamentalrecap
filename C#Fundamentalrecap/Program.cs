using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace C_Fundamentalrecap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.Write("Enter your FullName");
            // string name = Console.ReadLine();
            // int position = name.IndexOf(" ");
            // Console.WriteLine("the space is at "+position);

            Console.WriteLine("enter a sentence");
            string sentence = Console.ReadLine();
            Console.WriteLine("enter a word");
            string word = Console.ReadLine();
            int contains = sentence.IndexOf(word);
            Console.WriteLine(word + "is in the sentence");
                



        }
    }
}
