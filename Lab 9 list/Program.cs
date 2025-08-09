using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_9_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            List<string> formattedNames = new List<string>();

            Console.WriteLine("Enter 5 full names:");
            for (int i = 0; i < 5; i++) names.Add(Console.ReadLine());

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            
            foreach (string name in names)
            {
                formattedNames.Add(textInfo.ToTitleCase(name.ToLower()));
            }

            Console.WriteLine("Formatted Names:");
            foreach (string name in formattedNames) 
                Console.WriteLine(name);
        }
    }
    }

