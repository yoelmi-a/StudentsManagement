using StudentsManagement.Classes;
using System.Collections;

namespace StudentsManagement
{
    /// <summary>
    /// Main program class with menu and operations
    /// </summary>
    class Program
    {
        static Teacher teacher;

        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("   UNIVERSITY MANAGEMENT SYSTEM");
            Console.WriteLine("======================================\n");

            InitializeTeacher();
            ShowMainMenu();
        }

        // Initialize teacher information
        static void InitializeTeacher()
        {
            Console.Write("Enter teacher name: ");
            string name = Console.ReadLine();

            Console.Write("Enter teacher ID: ");
            string id = Console.ReadLine();

            teacher = new Teacher(name, id);
            Console.WriteLine($"\nWelcome, Professor {teacher.Name}!\n");
        }

        // Display main menu
        static void ShowMainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n========== MAIN MENU ==========");
                Console.WriteLine("1. Manage Subjects");
                Console.WriteLine("2. Manage Groups");
                Console.WriteLine("3. Manage Students");
                Console.WriteLine("4. Register Grades");
                Console.WriteLine("5. View Reports");
                Console.WriteLine("6. Exit");
                Console.WriteLine("================================");
                Console.Write("Select an option: ");

                Result choiceResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 6);

                if (!choiceResult.Success)
                {
                    Console.WriteLine($"ERROR: {choiceResult.Message}");
                    continue;
                }

                int choice = (int)choiceResult.Data;

                switch (choice)
                {
                    case 1:
                        ManageSubjects();
                        break;
                    case 2:
                        ManageGroups();
                        break;
                    case 3:
                        ManageStudents();
                        break;
                    case 4:
                        RegisterGrades();
                        break;
                    case 5:
                        ViewReports();
                        break;
                    case 6:
                        Console.WriteLine("\nThank you for using the system. Goodbye!");
                        return;
                }
            }
        }

        // Manage subjects menu
        static void ManageSubjects()
        {
            Console.WriteLine("\n----- MANAGE SUBJECTS -----");
            Console.WriteLine("1. Add Subject");
            Console.WriteLine("2. List Subjects");
            Console.Write("Select an option: ");

            Result choiceResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 2);

            if (!choiceResult.Success)
            {
                Console.WriteLine($"ERROR: {choiceResult.Message}");
                return;
            }

            int choice = (int)choiceResult.Data;

            if (choice == 1)
            {
                AddSubject();
            }
            else
            {
                ListSubjects();
            }
        }

        // Add a new subject
        static void AddSubject()
        {
            Console.Write("\nEnter subject name: ");
            Result nameResult = InputValidator.ValidateString(Console.ReadLine(), "Subject name");

            if (!nameResult.Success)
            {
                Console.WriteLine($"ERROR: {nameResult.Message}");
                return;
            }

            Console.Write("Enter subject code: ");
            Result codeResult = InputValidator.ValidateString(Console.ReadLine(), "Subject code");

            if (!codeResult.Success)
            {
                Console.WriteLine($"ERROR: {codeResult.Message}");
                return;
            }

            Subject subject = new Subject((string)nameResult.Data, (string)codeResult.Data);
            Result result = teacher.AddSubject(subject);

            if (result.Success)
            {
                Console.WriteLine($"SUCCESS: {result.Message}");
            }
            else
            {
                Console.WriteLine($"ERROR: {result.Message}");
            }
        }

        // List all subjects
        static void ListSubjects()
        {
            ArrayList subjects = teacher.GetAllSubjects();

            if (subjects.Count == 0)
            {
                Console.WriteLine("\nNo subjects registered yet.");
                return;
            }

            Console.WriteLine("\n----- SUBJECTS LIST -----");
            foreach (Subject subject in subjects)
            {
                Console.WriteLine($"Code: {subject.SubjectCode} | Name: {subject.SubjectName}");
            }
        }

        // Manage groups menu
        static void ManageGroups()
        {
            if (teacher.GetAllSubjects().Count == 0)
            {
                Console.WriteLine("\nERROR: No subjects available. Please add a subject first.");
                return;
            }

            Console.WriteLine("\n----- MANAGE GROUPS -----");
            Console.WriteLine("1. Add Group to Subject");
            Console.WriteLine("2. List Groups");
            Console.Write("Select an option: ");

            Result choiceResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 2);

            if (!choiceResult.Success)
            {
                Console.WriteLine($"ERROR: {choiceResult.Message}");
                return;
            }

            int choice = (int)choiceResult.Data;

            if (choice == 1)
            {
                AddGroup();
            }
            else
            {
                ListGroups();
            }
        }

        // Add a group to a subject
        static void AddGroup()
        {
            Console.Write("\nEnter subject code: ");
            string code = Console.ReadLine();

            Result subjectResult = teacher.FindSubjectByCode(code);

            if (!subjectResult.Success)
            {
                Console.WriteLine($"ERROR: {subjectResult.Message}");
                return;
            }

            Subject subject = (Subject)subjectResult.Data;

            Console.Write("Enter group name: ");
            Result nameResult = InputValidator.ValidateString(Console.ReadLine(), "Group name");

            if (!nameResult.Success)
            {
                Console.WriteLine($"ERROR: {nameResult.Message}");
                return;
            }

            Group group = new Group((string)nameResult.Data);
            Result result = subject.AddGroup(group);

            if (result.Success)
            {
                Console.WriteLine($"SUCCESS: {result.Message}");
            }
            else
            {
                Console.WriteLine($"ERROR: {result.Message}");
            }
        }

        // List all groups for all subjects
        static void ListGroups()
        {
            ArrayList subjects = teacher.GetAllSubjects();
            bool hasGroups = false;

            Console.WriteLine("\n----- GROUPS LIST -----");
            foreach (Subject subject in subjects)
            {
                ArrayList groups = subject.GetAllGroups();
                if (groups.Count > 0)
                {
                    hasGroups = true;
                    Console.WriteLine($"\nSubject: {subject.SubjectName} ({subject.SubjectCode})");
                    foreach (Group group in groups)
                    {
                        Console.WriteLine($"  - Group: {group.GroupName} ({group.GetStudentCount()} students)");
                    }
                }
            }

            if (!hasGroups)
            {
                Console.WriteLine("No groups registered yet.");
            }
        }

        // Manage students menu
        static void ManageStudents()
        {
            if (teacher.GetAllSubjects().Count == 0)
            {
                Console.WriteLine("\nERROR: No subjects available. Please add a subject first.");
                return;
            }

            Console.WriteLine("\n----- MANAGE STUDENTS -----");
            Console.WriteLine("1. Add Student to Group");
            Console.WriteLine("2. List Students");
            Console.Write("Select an option: ");

            Result choiceResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 2);

            if (!choiceResult.Success)
            {
                Console.WriteLine($"ERROR: {choiceResult.Message}");
                return;
            }

            int choice = (int)choiceResult.Data;

            if (choice == 1)
            {
                AddStudent();
            }
            else
            {
                ListStudents();
            }
        }

        // Add a student to a group
        static void AddStudent()
        {
            Console.Write("\nEnter subject code: ");
            string code = Console.ReadLine();

            Result subjectResult = teacher.FindSubjectByCode(code);

            if (!subjectResult.Success)
            {
                Console.WriteLine($"ERROR: {subjectResult.Message}");
                return;
            }

            Subject subject = (Subject)subjectResult.Data;

            Console.Write("Enter group name: ");
            string groupName = Console.ReadLine();

            Result groupResult = subject.FindGroupByName(groupName);

            if (!groupResult.Success)
            {
                Console.WriteLine($"ERROR: {groupResult.Message}");
                return;
            }

            Group group = (Group)groupResult.Data;

            // Student information
            Console.Write("Enter student ID: ");
            Result idResult = InputValidator.ValidateString(Console.ReadLine(), "Student ID");

            if (!idResult.Success)
            {
                Console.WriteLine($"ERROR: {idResult.Message}");
                return;
            }

            Console.Write("Enter student name: ");
            Result nameResult = InputValidator.ValidateString(Console.ReadLine(), "Student name");

            if (!nameResult.Success)
            {
                Console.WriteLine($"ERROR: {nameResult.Message}");
                return;
            }

            Console.Write("Enter student email: ");
            Result emailResult = InputValidator.ValidateString(Console.ReadLine(), "Student email");

            if (!emailResult.Success)
            {
                Console.WriteLine($"ERROR: {emailResult.Message}");
                return;
            }

            Console.WriteLine("Select student type:");
            Console.WriteLine("1. On-Campus");
            Console.WriteLine("2. Distance");
            Console.Write("Choice: ");

            Result typeResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 2);

            if (!typeResult.Success)
            {
                Console.WriteLine($"ERROR: {typeResult.Message}");
                return;
            }

            Student student;
            int type = (int)typeResult.Data;

            if (type == 1)
            {
                student = new OnCampusStudent((string)idResult.Data, (string)nameResult.Data, (string)emailResult.Data);
            }
            else
            {
                student = new DistanceStudent((string)idResult.Data, (string)nameResult.Data, (string)emailResult.Data);
            }

            Result result = group.AddStudent(student);

            if (result.Success)
            {
                Console.WriteLine($"SUCCESS: {result.Message}");
            }
            else
            {
                Console.WriteLine($"ERROR: {result.Message}");
            }
        }

        // List all students
        static void ListStudents()
        {
            ArrayList subjects = teacher.GetAllSubjects();
            bool hasStudents = false;

            Console.WriteLine("\n----- STUDENTS LIST -----");
            foreach (Subject subject in subjects)
            {
                ArrayList groups = subject.GetAllGroups();
                foreach (Group group in groups)
                {
                    ArrayList students = group.GetAllStudents();
                    if (students.Count > 0)
                    {
                        hasStudents = true;
                        Console.WriteLine($"\nSubject: {subject.SubjectName} | Group: {group.GroupName}");
                        foreach (Student student in students)
                        {
                            Console.WriteLine($"  - {student.GetStudentInfo()}");
                        }
                    }
                }
            }

            if (!hasStudents)
            {
                Console.WriteLine("No students registered yet.");
            }
        }

        // Register grades for students
        static void RegisterGrades()
        {
            Console.Write("\nEnter subject code: ");
            string code = Console.ReadLine();

            Result subjectResult = teacher.FindSubjectByCode(code);

            if (!subjectResult.Success)
            {
                Console.WriteLine($"ERROR: {subjectResult.Message}");
                return;
            }

            Subject subject = (Subject)subjectResult.Data;

            Console.Write("Enter group name: ");
            string groupName = Console.ReadLine();

            Result groupResult = subject.FindGroupByName(groupName);

            if (!groupResult.Success)
            {
                Console.WriteLine($"ERROR: {groupResult.Message}");
                return;
            }

            Group group = (Group)groupResult.Data;

            Console.Write("Enter student ID: ");
            string studentId = Console.ReadLine();

            Result studentResult = group.FindStudentById(studentId);

            if (!studentResult.Success)
            {
                Console.WriteLine($"ERROR: {studentResult.Message}");
                return;
            }

            Student student = (Student)studentResult.Data;

            Console.Write("Enter grade (0-100): ");
            Result gradeResult = InputValidator.ValidateDouble(Console.ReadLine(), 0, 100);

            if (!gradeResult.Success)
            {
                Console.WriteLine($"ERROR: {gradeResult.Message}");
                return;
            }

            student.AddGrade((double)gradeResult.Data);
            Console.WriteLine("SUCCESS: Grade registered successfully");
        }

        // View reports menu
        static void ViewReports()
        {
            if (teacher.GetAllSubjects().Count == 0)
            {
                Console.WriteLine("\nERROR: No subjects available.");
                return;
            }

            Console.WriteLine("\n----- VIEW REPORTS -----");
            Console.WriteLine("1. Grade Report by Group");
            Console.WriteLine("2. Pass Rate by Group");
            Console.Write("Select an option: ");

            Result choiceResult = InputValidator.ValidateChoice(Console.ReadLine(), 1, 2);

            if (!choiceResult.Success)
            {
                Console.WriteLine($"ERROR: {choiceResult.Message}");
                return;
            }

            int choice = (int)choiceResult.Data;

            if (choice == 1)
            {
                ShowGradeReport();
            }
            else
            {
                ShowPassRateReport();
            }
        }

        // Show grade report for a group
        static void ShowGradeReport()
        {
            Console.Write("\nEnter subject code: ");
            string code = Console.ReadLine();

            Result subjectResult = teacher.FindSubjectByCode(code);

            if (!subjectResult.Success)
            {
                Console.WriteLine($"ERROR: {subjectResult.Message}");
                return;
            }

            Subject subject = (Subject)subjectResult.Data;

            Console.Write("Enter group name: ");
            string groupName = Console.ReadLine();

            Result groupResult = subject.FindGroupByName(groupName);

            if (!groupResult.Success)
            {
                Console.WriteLine($"ERROR: {groupResult.Message}");
                return;
            }

            Group group = (Group)groupResult.Data;

            ArrayList students = group.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("\nNo students in this group.");
                return;
            }

            Console.WriteLine("\n========================================");
            Console.WriteLine($"GRADE REPORT - {subject.SubjectName}");
            Console.WriteLine($"Group: {group.GroupName}");
            Console.WriteLine("========================================\n");

            foreach (Student student in students)
            {
                Console.WriteLine($"Student: {student.Name} (ID: {student.Id})");
                Console.WriteLine($"Type: {student.GetStudentType()}");
                Console.WriteLine($"Grades: {student.GetGradesAsString()}");
                Console.WriteLine($"Average: {student.CalculateAverage():F2}");
                Console.WriteLine($"Status: {(student.IsPassed() ? "PASSED" : "FAILED")}");
                Console.WriteLine("----------------------------------------");
            }
        }

        // Show pass rate report for a group
        static void ShowPassRateReport()
        {
            Console.Write("\nEnter subject code: ");
            string code = Console.ReadLine();

            Result subjectResult = teacher.FindSubjectByCode(code);

            if (!subjectResult.Success)
            {
                Console.WriteLine($"ERROR: {subjectResult.Message}");
                return;
            }

            Subject subject = (Subject)subjectResult.Data;

            Console.Write("Enter group name: ");
            string groupName = Console.ReadLine();

            Result groupResult = subject.FindGroupByName(groupName);

            if (!groupResult.Success)
            {
                Console.WriteLine($"ERROR: {groupResult.Message}");
                return;
            }

            Group group = (Group)groupResult.Data;

            Console.WriteLine("\n========================================");
            Console.WriteLine($"PASS RATE REPORT - {subject.SubjectName}");
            Console.WriteLine($"Group: {group.GroupName}");
            Console.WriteLine("========================================\n");

            int totalStudents = group.GetStudentCount();
            double passPercentage = group.GetPassedPercentage();

            Console.WriteLine($"Total Students: {totalStudents}");
            Console.WriteLine($"Pass Rate: {passPercentage:F2}%");
            Console.WriteLine("========================================");
        }
    }
}