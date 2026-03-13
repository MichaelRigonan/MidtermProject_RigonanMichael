using System;
using System.Collections.Generic;
using System.IO;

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
        public string Year { get; set; }
        public List<Subject> EnrolledSubjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        static List<Student> students = new List<Student>();
        static string filePath = "StudentsRecords.txt";

        static void Main(string[] args)
        {
            LoadData(); // Load from text file

            while (true)
            {
                Console.WriteLine("\n╔═══════════════════════════╗");
                Console.WriteLine("║         MAIN MENU         ║");
                Console.WriteLine("╠═══════════════════════════╣");
                Console.WriteLine("║ 1. Register Student       ║");
                Console.WriteLine("║ 2. Enroll Student Subjects║");
                Console.WriteLine("║ 3. Enter Grades           ║");
                Console.WriteLine("║ 4. Show Grade by Student  ║");
                Console.WriteLine("║ 5. Exit                   ║");
                Console.WriteLine("╚═══════════════════════════╝");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                if (choice == "1") { RegisterStudent(); }
                else if (choice == "2") { EnrollSubjects(); }
                else if (choice == "3") { EnterGrades(); }
                else if (choice == "4") { ShowGrades(); }
                else if (choice == "5") { break; }
                else
                {
                    Console.WriteLine("\n╔═══════════════════════════╗");
                    Console.WriteLine("║      Invalid option!      ║");
                    Console.WriteLine("╚═══════════════════════════╝");
                }
            }
        }

        static void RegisterStudent()
        {
            Student s = new Student();
            Console.WriteLine("\n╔════════════════════════════╗");
            Console.WriteLine("║    Register New Student     ║");
            Console.WriteLine("╚═════════════════════════════╝");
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
            Console.WriteLine("\n╔═══════════════════════════════════════╗");
            Console.WriteLine("║ Student registered and saved to file! ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");

        }

        static void EnrollSubjects()
        {
            Console.Write("\nEnter Last Name: ");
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
                Console.WriteLine("\n╔════════════════════╗");
                Console.WriteLine("║   Subject added!   ║");
                Console.WriteLine("╚════════════════════╝");
            }
        }

        static void EnterGrades()
        {
            Console.Write("\nEnter Last Name: ");
            string lastName = Console.ReadLine();
            Student s = FindStudent(lastName);

            if (s != null)
            {
                foreach (var sub in s.EnrolledSubjects)
                {
                    Console.Write($"Grade for {sub.SubjectName}: ");
                    sub.Grade = double.Parse(Console.ReadLine());
                }
                SaveData();
            }
        }

        static void ShowGrades()
        {
            Console.Write("\nEnter Last Name: ");
            string lastName = Console.ReadLine();
            Student s = FindStudent(lastName);

            if (s != null)
            {
                Console.WriteLine($"\n{s.LastName}, {s.FirstName}, {s.Course}-{s.Year}");
                foreach (var sub in s.EnrolledSubjects)
                {

                    Console.WriteLine($"{sub.SubjectName} = {sub.Grade}");

                }
            }
        }

        static Student FindStudent(string lastName)
        {
            foreach (var s in students)
            {
                if (s.LastName.ToLower() == lastName.ToLower()) return s;
            }
            return null;
        }

        // --- NEW TEXT FILE SAVING LOGIC ---
        static void SaveData()
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (Student s in students)
                {
                    // Write student basic info
                    writer.WriteLine($"{s.FirstName}\n {s.MiddleInitial}\n {s.LastName}\n{s.Birthdate}\n{s.Age}\n{s.Address}\n{s.ContactNumber}\n{s.Course}\n{s.Year}");

                    // Write subjects on the same line or use a special marker
                    foreach (var sub in s.EnrolledSubjects)
                    {
                        writer.WriteLine($"SUB:{sub.SubjectID},{sub.SubjectName},{sub.Grade}");
                    }
                    writer.WriteLine("Student Information");
                }
            }
        }

        static void LoadData()
        {
            if (!File.Exists(filePath)) return;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                Student currentStudent = null;

                while ((line = reader.ReadLine()) != null)
                {
                    if (line == "Student Information")
                    {
                        if (currentStudent != null) students.Add(currentStudent);
                        currentStudent = null;
                    }
                    else if (line.StartsWith("SUB:"))
                    {
                        string[] subData = line.Substring(4).Split(',');
                        currentStudent.EnrolledSubjects.Add(new Subject
                        {
                            SubjectID = subData[0],
                            SubjectName = subData[1],
                            Grade = double.Parse(subData[2])
                        });
                    }
                    else
                    {
                        string[] d = line.Split('|');
                        currentStudent = new Student
                        {
                            FirstName = d[0],
                            MiddleInitial = d[1],
                            LastName = d[2],
                            Birthdate = d[3],
                            Age = int.Parse(d[4]),
                            Address = d[5],
                            ContactNumber = d[6],
                            Course = d[7],
                            Year = d[8]
                        };
                    }
                }
            }
        }
    }
}