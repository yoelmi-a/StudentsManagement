using System.Collections;

namespace StudentsManagement.Classes
{
    /// <summary>
    /// Class representing a teacher who manages subjects
    /// </summary>
    public class Teacher
    {
        public string Name { get; set; }
        public string Id { get; set; }
        private ArrayList subjects;

        public Teacher(string name, string id)
        {
            Name = name;
            Id = id;
            subjects = new ArrayList();
        }

        // Add a subject to the teacher
        public Result AddSubject(Subject subject)
        {
            try
            {
                if (subject == null)
                {
                    return new Result(false, "Subject cannot be null");
                }

                // Check if subject already exists
                foreach (Subject s in subjects)
                {
                    if (s.SubjectCode == subject.SubjectCode)
                    {
                        return new Result(false, "Subject with this code already exists");
                    }
                }

                subjects.Add(subject);
                return new Result(true, "Subject added successfully", subject);
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error adding subject: {ex.Message}");
            }
        }

        // Find a subject by code
        public Result FindSubjectByCode(string code)
        {
            try
            {
                foreach (Subject subject in subjects)
                {
                    if (subject.SubjectCode.Equals(code, StringComparison.OrdinalIgnoreCase))
                    {
                        return new Result(true, "Subject found", subject);
                    }
                }
                return new Result(false, "Subject not found");
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error finding subject: {ex.Message}");
            }
        }

        // Get all subjects
        public ArrayList GetAllSubjects()
        {
            return subjects;
        }
    }
}
