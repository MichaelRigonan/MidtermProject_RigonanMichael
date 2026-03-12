using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudentManagementSystem
{
    class Subject
    {
        public string SubjectID { get; set; }
        public string SubjectName { get; set; }
        public double Grade { get; set; }
    }

    class Student
    {
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public string Birthdate { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Course { get; set; }

        public List<Subject> EnrolledSubjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        static List<Student> students = new List<Student>();
        static string filePath = "students_data.json"; 

        static void Main(string[] args)
        {
            LoadData();

            while (true)
            {
                Console.WriteLine("\n--- MAIN MENU ---");
                Console.WriteLine("1. Register Student");
                Console.WriteLine("2. Enroll Student Subjects");
                Console.WriteLine("3. Enter Grades");
                Console.WriteLine("4. Show Grade by Student");
                Console.WriteLine("5. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                if (choice == "1") RegisterStudent();
                else if (choice == "2") EnrollSubjects();
                else if (choice == "3") EnterGrades();
                else if (choice == "4") ShowGrades();
                else if (choice == "5") break;
                else Console.WriteLine("Invalid option!");
            }
        }

        static void RegisterStudent()
        {
            Student s = new Student();
            Console.WriteLine("\n--- Register New Student ---");
            Console.Write("First Name: "); s.FirstName = Console.ReadLine();
            Console.Write("Middle Initial: "); s.MiddleInitial = Console.ReadLine();
            Console.Write("Last Name: "); s.LastName = Console.ReadLine();
            Console.Write("Birthdate: "); s.Birthdate = Console.ReadLine();
            Console.Write("Age: "); s.Age = int.Parse(Console.ReadLine());
            Console.Write("Address: "); s.Address = Console.ReadLine();
            Console.Write("Contact Number: "); s.ContactNumber = Console.ReadLine();
            Console.Write("Course: "); s.Course = Console.ReadLine();
            Console.Write("Year: "); s.Year = Console.ReadLine();

            students.Add(s);
            SaveData();
            Console.WriteLine("Student registered and saved to file!");
        }

        static void EnrollSubjects()
        {
            Console.Write("\nEnter Last Name of student to enroll: ");
            string lastName = Console.ReadLine();
            Student s = FindStudent(lastName);

            if (s != null)
            {
                Subject sub = new Subject();
                Console.Write("Enter Subject ID: "); sub.SubjectID = Console.ReadLine();
                Console.Write("Enter Subject Name: "); sub.SubjectName = Console.ReadLine();
                sub.Grade = 0;

                s.EnrolledSubjects.Add(sub);
                SaveData();
                Console.WriteLine("Subject added to student's record!");
            }
        }
        static void EnterGrades()
        {
            Console.Write("\nEnter Last Name of student: ");
            string lastName = Console.ReadLine();
            Student s = FindStudent(lastName);

            if (s != null)
            {
                if (s.EnrolledSubjects.Count == 0)
                {
                    Console.WriteLine("No subjects enrolled for this student.");
                    return;
                }

                foreach (var sub in s.EnrolledSubjects)
                {
                    Console.Write($"Enter grade for {sub.SubjectName} ({sub.SubjectID}): ");
                    sub.Grade = double.Parse(Console.ReadLine());
                }
                SaveData();
                Console.WriteLine("Grades updated and saved!");
            }
        }

        static void ShowGrades()
        {
            Console.Write("\nEnter Last Name of student: ");
            string lastName = Console.ReadLine();
            Student s = FindStudent(lastName);

            if (s != null)
            {
                Console.WriteLine($"\n{s.LastName}, {s.FirstName}, {s.Course}-{s.Year}");
                foreach (var sub in s.EnrolledSubjects)
                {
                    Console.WriteLine($"{sub.SubjectName} ------- {sub.Grade}");
                }
            }
        }

        static Student FindStudent(string lastName)
        {
            foreach (var s in students)
            {
                if (s.LastName.ToLower() == lastName.ToLower()) return s;
            }
            Console.WriteLine("Error: Student not registered!");
            return null;
        }

        static void SaveData()
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        static void LoadData()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                students = JsonSerializer.Deserialize<List<Student>>(json);
            }
        }
    }
}