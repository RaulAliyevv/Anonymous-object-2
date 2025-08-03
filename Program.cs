using System;

namespace UniversityApp
{
    class Student
    {
        
        public string Name;
        public string Surname;
        public string Group;
        public int Point;
        public bool IsGraduated;
       
        public Student(string name, string surname, string group, int point)
        {
            Name = name;
            Surname = surname;
            Group = group;
            Point = point;
            IsGraduated = point >= 65; 
        }

        public void PrintInfo()
        {
            Console.WriteLine("Student Info:");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Surname: {Surname}");
            Console.WriteLine($"Group: {Group}");
            Console.WriteLine($"Point: {Point}");
            Console.WriteLine($"Is Graduated: {IsGraduated}");
        }

        public void CheckGraduation()
        {
            if (IsGraduated)
                Console.WriteLine($"{Name} {Surname} mezun olub.");
            else
                Console.WriteLine($"{Name} {Surname} mezun olmayıb.");
        }

        public void GetDiplomDegree()
        {
            if (Point < 65)
            {
                Console.WriteLine("Diplom yoxdur.");
            }
            else if (Point >= 65 && Point < 80)
            {
                Console.WriteLine("Adi diplom.");
            }
            else if (Point >= 80 && Point < 90)
            {
                Console.WriteLine("Şərəf diplomu.");
            }
            else if (Point >= 90)
            {
                Console.WriteLine("Yüksək şərəf diplomu.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Aykhan", "Aliyev", "PB101", 53);

            student1.PrintInfo();
            student1.CheckGraduation();
            student1.GetDiplomDegree();

            Console.WriteLine();

            Student student2 = new Student("Orxan", "Məmmədov", "PB102", 80);
            student2.PrintInfo();
            student2.CheckGraduation();
            student2.GetDiplomDegree();
        }
    }
}
