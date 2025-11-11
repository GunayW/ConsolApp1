using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleProject
{
    internal class Helper
    {
        public static string NameError(string s)
        {


            string input;
            while (true)
            {
                Console.Write(s);
                input = Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(input)) //errorumu gpt ile tapdm bu hisseni ai ile yazmisamm
                {
                    Console.WriteLine("Minimum 3 simvol olmalıdır!");
                    continue;
                }

                input = input.Trim(); // artıq null olmadığını bilirik

                if (input.Length < 3) // uzunluq yoxlaması
                {
                    Console.WriteLine("Minimum 3 simvol olmalıdır!");
                    continue;
                }
                if (!char.IsUpper(input[0]))
                {
                    Console.WriteLine("Böyük hərflə baslamalidir");
                    continue;
                }
                if (!char.IsUpper(input[0]))
                {
                    Console.WriteLine("boyuuk herfle başlamalidi");
                    continue;
                }
                break;
            }
            return input;

        }
        public static string ClassroomError(string s)
        {
            string input;
            while (true)
            {
                Console.Write(s);
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine($"ad bos la bilmez");
                    continue;
                }
                input = input.Trim();
                if (input.Length!=5)
                {
                    Console.WriteLine($"ad 5 herfdewn ibaret olmalidir");
                    continue;
                }
                char c1 = input[0];
                char c2 = input[1];
                if (!char.IsUpper(c1) || !char.IsUpper(c2))
                {
                    Console.WriteLine($"ilk 2 herf boyuk olmalidi");
                    continue;
                }
                //for (int i = 2; i < 5; i++)
                //{

                //    char c = input[i];
                //    if (c >= '0' && c <= '9')
                //    {
                //        Console.WriteLine($"reqemdır");
                //    }
                //}
                bool digitsOk = true; 
                for (int i = 2; i < 5; i++)
                {
                    if (!char.IsDigit(input[i]))
                    {
                        digitsOk = false;
                        break;
                    }   
                }
                if (!digitsOk)
                {
                    Console.WriteLine("Son 3 simvol rəqəm olmalıdır!");
                    continue;
                }

                return input;
            }

        }
    }
}


