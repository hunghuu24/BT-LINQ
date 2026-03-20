//Nguyễn Hữu Hưng 2415053122322 225LTC#02
using System;
using System.Collections.Generic;
using System.Linq;
namespace Phan2
{
    class Student { 
        public int Id { get; set; } 
        public string Name { get; set; } 
        public double Score { get; set; } 
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 }
            };
            // Bài 8
            var svgioi = students.Where(x => x.Score >= 8);
            Console.Write("Sinh vien gioi: ");
            foreach (var student in svgioi)
                Console.Write(student.Name + " ");
            //Bài 9
            var ten = students.Select(x => x.Name);
            Console.Write("\nDanh sach sinh vien: ");
            foreach (var student in svgioi)
                Console.Write(student.Name + " ");
            //Bài 10
            var giamDan = students.OrderByDescending(x => x.Score);
            Console.Write("\nSap xep giam dan theo diem so: ");
            foreach (var student in svgioi)
                Console.Write(student.Name + " ");
            //Bài 11
            var diemMax = students.OrderByDescending(x => x.Score).First();
            Console.WriteLine($"\nSinh vien co diem cao nhat: {diemMax.Name}");
            //Bài 12
            var dat = students.Count(x => x.Score > 7);
            Console.WriteLine($"Co {dat} sinh vien dat");
            //Bài 13
            var dauTien = students.OrderByDescending(x => x.Score > 7).FirstOrDefault();
            Console.WriteLine($"Sinh vien dau tien co diem > 7: {dauTien.Name}");
            //Bài 14
            var rot = students.Any(x => x.Score < 5);
            if (rot)
                Console.WriteLine("Co sinh vien rot");
            else
                Console.WriteLine("Khong co sinh vien rot");
            //Bài 18
            var nhom = students.GroupBy(s =>
            {
                if (s.Score >= 8) return "Gioi: ";
                else if (s.Score >= 6) return "\nKha: ";
                else return "\nTrung binh: ";
            });
            foreach (var g in nhom)
            {
                Console.Write(g.Key);
                foreach (var sv in g)
                    Console.Write(sv.Name + " ");
            }
            //Bài 20
            var top3 = students.OrderByDescending(s => s.Score).Take(3);
            Console.Write("\nTop 3 sinh vien: ");
            foreach (var x in top3)
                Console.Write(x.Name + " ");
        } 
    }
}
