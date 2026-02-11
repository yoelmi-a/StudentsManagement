using System.Collections;

namespace StudentsManagement.Classes
{
    /// <summary>
    /// Base class representing a student
    /// </summary>
    public abstract class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        private ArrayList grades;

        public Student(string id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
            grades = new ArrayList();
        }

        // Add a grade to the student's record
        public void AddGrade(double grade)
        {
            grades.Add(grade);
        }

        // Calculate the average grade
        public double CalculateAverage()
        {
            if (grades.Count == 0)
                return 0;

            double sum = 0;
            foreach (double grade in grades)
            {
                sum += grade;
            }
            return sum / grades.Count;
        }

        // Check if the student passed (grade >= 70)
        public bool IsPassed()
        {
            return CalculateAverage() >= 70;
        }

        // Get all grades as a formatted string
        public string GetGradesAsString()
        {
            if (grades.Count == 0)
                return "No grades";

            string result = "";
            for (int i = 0; i < grades.Count; i++)
            {
                result += grades[i];
                if (i < grades.Count - 1)
                    result += ", ";
            }
            return result;
        }

        // Abstract method to be overridden by derived classes
        public abstract string GetStudentType();

        // Virtual method to display student information
        public virtual string GetStudentInfo()
        {
            return $"ID: {Id} | Name: {Name} | Type: {GetStudentType()} | Average: {CalculateAverage():F2} | Status: {(IsPassed() ? "PASSED" : "FAILED")}";
        }
    }

}
