using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyHocSinh
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Student(int id, string name, int age)
        {
            this.Id = id;
            this.Name = name;
            this.Age = age;
        }

        public override string ToString()
        {
            return $"ID: {Id}  Tên: {Name}  Tuổi: {Age}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> listStudents = new List<Student>()
            {
                new Student(1, "An", 14),
                new Student(2, "Bao", 16),
                new Student(3, "Chau", 18),
                new Student(4, "Anh", 15),
                new Student(5, "Dat", 20),
                new Student(6, "Nghi", 17)
            };

            Console.WriteLine("- a. Danh sách toàn bộ học sinh ");
            listStudents.ForEach(s => Console.WriteLine(s.ToString()));

            Console.WriteLine("\n- b. Học sinh có tuổi từ 15 đến 18 ");
            var age15to18 = listStudents.Where(s => s.Age >= 15 && s.Age <= 18).ToList();
            age15to18.ForEach(s => Console.WriteLine(s.ToString()));

            Console.WriteLine("\n- c. Học sinh có tên bắt đầu bằng chữ 'A' ");
            var nameStartA = listStudents.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)).ToList();
            nameStartA.ForEach(s => Console.WriteLine(s.ToString()));

            Console.WriteLine("\n- d. Tổng tuổi của tất cả học sinh ");
            int totalAge = listStudents.Sum(s => s.Age);
            Console.WriteLine($"Tổng tuổi: {totalAge}");

            Console.WriteLine("\n- e. Học sinh có tuổi lớn nhất ");
            int maxAge = listStudents.Max(s => s.Age); 
            var oldestStudents = listStudents.Where(s => s.Age == maxAge).ToList(); 
            oldestStudents.ForEach(s => Console.WriteLine(s.ToString()));

            Console.WriteLine("\n- f. Danh sách sắp xếp theo tuổi tăng dần ");
            var sortedList = listStudents.OrderBy(s => s.Age).ToList();
            sortedList.ForEach(s => Console.WriteLine(s.ToString()));

            Console.ReadKey();
        }
    }
}