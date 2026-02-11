using System.Collections;

namespace StudentsManagement.Classes
{
    /// <summary>
    /// Class representing a group of students
    /// </summary>
    public class Group
    {
        public string GroupName { get; set; }
        private ArrayList students;

        public Group(string groupName)
        {
            GroupName = groupName;
            students = new ArrayList();
        }

        // Add a student to the group
        public Result AddStudent(Student student)
        {
            try
            {
                if (student == null)
                {
                    return new Result(false, "Student cannot be null");
                }

                // Check if student already exists
                foreach (Student s in students)
                {
                    if (s.Id == student.Id)
                    {
                        return new Result(false, "Student with this ID already exists in the group");
                    }
                }

                students.Add(student);
                return new Result(true, "Student added successfully", student);
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error adding student: {ex.Message}");
            }
        }

        // Find a student by ID
        public Result FindStudentById(string id)
        {
            try
            {
                foreach (Student student in students)
                {
                    if (student.Id == id)
                    {
                        return new Result(true, "Student found", student);
                    }
                }
                return new Result(false, "Student not found");
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error finding student: {ex.Message}");
            }
        }

        // Get all students in the group
        public ArrayList GetAllStudents()
        {
            return students;
        }

        // Calculate percentage of passed students
        public double GetPassedPercentage()
        {
            if (students.Count == 0)
                return 0;

            int passedCount = 0;
            foreach (Student student in students)
            {
                if (student.IsPassed())
                {
                    passedCount++;
                }
            }

            return (double)passedCount / students.Count * 100;
        }

        // Get total number of students
        public int GetStudentCount()
        {
            return students.Count;
        }
    }
}
