
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTrenLop
{
    class SinhVien
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
        public string Khoa { get; set; }
        public int Year { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Name} - {Score} - {Khoa} - {Year}";
        }
    }
    //Nguyễn Hữu Hưng 2415053122322 225LTC#02
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rd = new Random();

            List<SinhVien> students = new List<SinhVien>();

            string[] ten = { "An", "Binh", "Chi", "Dung", "Huy", "Lan", "Minh", "Nam", "Phuc", "Trang" };
            string[] khoa = { "CNTT", "QTKD", "KT" };

            for (int i = 1; i <= 20; i++)
            {
                students.Add(new SinhVien
                {
                    Id = i,
                    Name = ten[rd.Next(ten.Length)],
                    Score = Math.Round(rd.NextDouble() * 10, 2),
                    Khoa = khoa[rd.Next(khoa.Length)],
                    Year = rd.Next(2022, 2025)
                });
            }
            var max = students.Max(s => s.Score);
            var min = students.Min(s => s.Score);

            Console.WriteLine($"Max: {max}, Min: {min}");
            var cntt = students.Where(s => s.Khoa == "CNTT");

            Console.WriteLine("\nSV khoa CNTT:");
            foreach (var sv in cntt)
                Console.WriteLine(sv);
            var top10 = students
            .OrderByDescending(s => s.Score)
            .Take(10);

            Console.WriteLine("\nTop 10:");
            foreach (var sv in top10)
                Console.WriteLine(sv);
            var hienTai = students.Where(s => s.Year >= 2023);

            Console.WriteLine("\nSV hien tai:");
            foreach (var sv in hienTai)
                Console.WriteLine(sv);
        }
    }
}
