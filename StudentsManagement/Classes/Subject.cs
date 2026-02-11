using System.Collections;

namespace StudentsManagement.Classes
{
    /// <summary>
    /// Class representing a subject with multiple groups
    /// </summary>
    public class Subject
    {
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        private ArrayList groups;

        public Subject(string subjectName, string subjectCode)
        {
            SubjectName = subjectName;
            SubjectCode = subjectCode;
            groups = new ArrayList();
        }

        // Add a group to the subject
        public Result AddGroup(Group group)
        {
            try
            {
                if (group == null)
                {
                    return new Result(false, "Group cannot be null");
                }

                // Check if group already exists
                foreach (Group g in groups)
                {
                    if (g.GroupName == group.GroupName)
                    {
                        return new Result(false, "Group with this name already exists");
                    }
                }

                groups.Add(group);
                return new Result(true, "Group added successfully", group);
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error adding group: {ex.Message}");
            }
        }

        // Find a group by name
        public Result FindGroupByName(string groupName)
        {
            try
            {
                foreach (Group group in groups)
                {
                    if (group.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase))
                    {
                        return new Result(true, "Group found", group);
                    }
                }
                return new Result(false, "Group not found");
            }
            catch (Exception ex)
            {
                return new Result(false, $"Error finding group: {ex.Message}");
            }
        }

        // Get all groups
        public ArrayList GetAllGroups()
        {
            return groups;
        }
    }
}
