namespace StudentsManagement.Classes
{
    /// <summary>
    /// Class representing an on-campus student
    /// </summary>
    public class OnCampusStudent : Student
    {
        public OnCampusStudent(string id, string name, string email)
            : base(id, name, email)
        {
        }

        public override string GetStudentType()
        {
            return "On-Campus";
        }
    }
}
