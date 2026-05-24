// DTOs/Common.cs
namespace Coursework.DTO.Common
{
    public struct GroupShortInfo
    {
        public int Id { get; set; }
        public int Course { get; set; }
        public string DisplayName { get; set; }

        public GroupShortInfo(int id, int course, string displayName)
        {
            Id = id;
            Course = course;
            DisplayName = displayName;
        }
    }

    public struct StudentShortInfo
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public int GroupId { get; set; }

        public StudentShortInfo(int id, string displayName, int groupId)
        {
            Id = id;
            DisplayName = displayName;
            GroupId = groupId;
        }
    }

    public struct SubjectShortInfo
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public SubjectShortInfo(int id, string title)
        {
            Id = id;
            Title = title;
        }
    }

    public struct GradeWithSubject
    {
        public int Id { get; set; }
        public int GradeValue { get; set; }
        public string SubjectTitle { get; set; }

        public GradeWithSubject(int id, int gradeValue, string subjectTitle)
        {
            Id = id;
            GradeValue = gradeValue;
            SubjectTitle = subjectTitle;
        }
    }
}
