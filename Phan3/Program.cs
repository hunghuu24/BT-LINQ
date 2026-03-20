//Nguyễn Hữu Hưng 2415053122322 225LTC#02
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phan3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 1, 2, 2, 3, 4, 4, 5};
            //Bài 15
            var loaiTrung = numbers.Distinct();
            foreach (var x in loaiTrung)
                Console.Write(x + " ");
            //Bài 16
            var tong = numbers.Sum();
            Console.WriteLine($"\nTong cac so: {tong}");
            //Bài 17
            var trungBinh = numbers.Average();
            Console.WriteLine($"Trung binh cac so: {trungBinh}");
            //Bài 19
            var maxAppear = numbers.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
            Console.WriteLine($"So xuat hien nhieu nhat: {maxAppear}");
        }
    }
}
