using System;
using System.Security.Cryptography;

namespace Assignment_10._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int> { 2, -1, 3, -3, 10, -200 };

            var evenNums = from num in list
                           where num > 0
                           select num;
            string result = string.Join(",", evenNums);
            Console.Write("{");
            Console.Write(result);
            Console.Write("}");
        }
    }
}
