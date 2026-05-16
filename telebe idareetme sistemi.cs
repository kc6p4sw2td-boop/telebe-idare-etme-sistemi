
using System;
using System.Collections.Generic;

namespace StudentTeacherSystem
{
    
    class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }

        public Teacher(int id, string name, string subject)
        {
            Id = id;
            Name = name;
            Subject = subject;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Müəllim ID: {Id} | Ad: {Name} | Fənn: {Subject}");
        }
    }

    
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Grade { get; set; }

        public Student(int id, string name, double grade)
        {
            Id = id;
            Name = name;
            Grade = grade;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Tələbə ID: {Id} | Ad: {Name} | Qiymət Ortalaması: {Grade}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
        
            List<Teacher> teachers = new List<Teacher>();
            List<Student> students = new List<Student>();

            
            teachers.Add(new Teacher(1, "Əli Müəllim", "Riyaziyyat"));
            teachers.Add(new Teacher(2, "Vəfâ Müəllimə", "Proqramlaşdırma"));

            students.Add(new Student(101, "Rəşad", 85.5));
            students.Add(new Student(102, "Lalə", 92.0));

            Console.WriteLine("--- SİSTEMƏ XOŞ GƏLMİSİNİZ ---");

            
            Console.WriteLine("\n--- Müəllimlərin Siyahısı ---");
            foreach (var teacher in teachers)
            {
                teacher.DisplayInfo();
            }

            
            Console.WriteLine("\n--- Tələbələrin Siyahısı ---");
            foreach (var student in teachers) 
            {
                student.DisplayInfo();
            }

            Console.ReadKey();
        }
    }
}