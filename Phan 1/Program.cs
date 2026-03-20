//Nguyễn Hữu Hưng 2415053122322 225LTC#02
using System;
using System.Collections.Generic;
using System.Linq;
namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Bai 1
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var sochan = numbers.Where(x => x % 2 == 0);
            Console.Write("Cac so chan: ");
            foreach (var x in sochan)
                Console.Write(x + " ");
            //Bai 2
            var so = numbers.Where(x => x > 5);
            Console.Write("\nCac so lon hon 5: ");
            foreach (var x in so)
                Console.Write(x + " ");
            //Bai 3
            var tangDan = numbers.OrderBy(x => x);
            Console.Write("\nSap xep tang dan: ");
            foreach (var x in tangDan)
                Console.Write(x + " ");
            //Bai 4
            var giamDan = numbers.OrderByDescending(x => x);
            Console.Write("\nSap xep giam dan: ");
            foreach (var x in giamDan)
                Console.Write(x + " ");
            //Bai 5
            var binhPhuong = numbers.Select(x => x * x);
            Console.Write("\nBinh phuong cac so: ");
            foreach (var x in binhPhuong)
                Console.Write(x + " ");
            //Bai 6
            int demChan = numbers.Count(x => x % 2 == 0);
            Console.Write($"\nCo {demChan} so chan");
            //Bai 7
            Console.WriteLine();
            bool coLonHon10 = numbers.Any(x => x > 10);
            if (coLonHon10)
                Console.Write("Co so lon hon 10");
            else
                Console.Write("Khong co so lon hon 10");

        }
    }
}
