namespace StudentsManagement.Classes
{
    /// <summary>
    /// Class representing a distance learning student
    /// </summary>
    public class DistanceStudent : Student
    {
        public DistanceStudent(string id, string name, string email)
            : base(id, name, email)
        {
        }

        public override string GetStudentType()
        {
            return "Distance";
        }

        public override string GetStudentInfo()
        {
            return base.GetStudentInfo() + " (Remote)";
        }
    }
}
