// Database/DBController.cs
using Microsoft.EntityFrameworkCore;

using Coursework.Models;
using Coursework.DTO.Common;

namespace Coursework.Database
{
    public class DbController : IDisposable
    {
        private readonly Context _context;
        private bool _disposed = false;

        public DbController(Context context)
        {
            _context = context;
        }

        #region GroupsOperations
        public Group CreateGroup(int courseNumber, string groupDesignation)
        {
            var group = new Group
            {
                CourseNumber = courseNumber,
                GroupDesignation = groupDesignation
            };
            _context.Groups.Add(group);
            _context.SaveChanges();

            return group;
        }

        public Group? GetGroupById(int id)
        {
            return _context.Groups
                .Include(g => g.Students)
                .FirstOrDefault(g => g.Id == id);
        }

        public List<Group> GetAllGroups()
        {
            return _context.Groups
                .Include(g => g.Students)
                .OrderBy(g => g.CourseNumber)
                .ThenBy(g => g.GroupDesignation)
                .ToList();
        }

        public List<Group> GetGroupsByCourse(int courseNumber)
        {
            return _context.Groups
                .Include(g => g.Students)
                .Where(g => g.CourseNumber == courseNumber)
                .OrderBy(g => g.GroupDesignation)
                .ToList();
        }

        public List<GroupShortInfo> GetGroupsShortInfo()
        {
            return _context.Groups
                .OrderBy(g => g.CourseNumber)
                .ThenBy(g => g.GroupDesignation)
                .Select(g => new GroupShortInfo(
                    g.Id,
                    g.CourseNumber,
                    g.GroupDesignation
                ))
                .ToList();
        }

        public bool UpdateGroup(int id, int newCourseNumber, string newGroupDesignation)
        {
            var group = _context.Groups.Find(id);
            if (group == null) return false;

            group.CourseNumber = newCourseNumber;
            group.GroupDesignation = newGroupDesignation;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteGroup(int id)
        {
            var group = _context.Groups.Find(id);
            if (group == null) return false;

            _context.Groups.Remove(group);
            _context.SaveChanges();
            return true;
        }

        public bool GroupExists(int groupId)
        {
            return _context.Groups.Any(g => g.Id == groupId);
        }
        #endregion
        
        #region StudentsOperations
        public Student CreateStudent(string name, string midName, string lastName, int groupId)
        {
            var student = new Student
            {
                Name = name,
                MidName = midName,
                LastName = lastName,
                GroupId = groupId
            };
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }

        public Student? GetStudentById(int id)
        {
            return _context.Students
                .Include(s => s.Group)
                .Include(s => s.Grades)
                    .ThenInclude(g => g.Subject)
                .FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students
                .Include(s => s.Group)
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.Name)
                .ToList();
        }

        public List<StudentShortInfo> GetStudentsShortInfo()
        {
            return _context.Students
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.Name)
                .Select(s => new StudentShortInfo(
                    s.Id,
                    $"{s.LastName} {s.Name} {s.MidName}",
                    s.GroupId
                ))
                .ToList();
        }

        public List<Student> GetStudentsByGroup(int groupId)
        {
            return _context.Students
                .Include(s => s.Group)
                .Where(s => s.GroupId == groupId)
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.Name)
                .ToList();
        }

        public bool UpdateStudent(int id, string name, string midName, string lastName, int groupId)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;

            student.Name = name;
            student.MidName = midName;
            student.LastName = lastName;
            student.GroupId = groupId;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;

            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }

        public bool StudentExists(int studentId)
        {
            return _context.Students.Any(s => s.Id == studentId);
        }
        #endregion

        #region SubjectsOperations
        public Subject CreateSubject(string title)
        {
            var subject = new Subject { Title = title };
            _context.Subjects.Add(subject);
            _context.SaveChanges();
            return subject;
        }

        public Subject? GetSubjectById(int id)
        {
            return _context.Subjects
                .Include(s => s.Grades)
                .FirstOrDefault(s => s.Id == id);
        }

        public List<Subject> GetAllSubjects()
        {
            return _context.Subjects
                .OrderBy(s => s.Title)
                .ToList();
        }

        public List<SubjectShortInfo> GetSubjectsShortInfo()
        {
            return _context.Subjects
                .OrderBy(s => s.Title)
                .Select(s => new SubjectShortInfo(s.Id, s.Title))
                .ToList();
        }

        public bool UpdateSubject(int id, string newTitle)
        {
            var subject = _context.Subjects.Find(id);
            if (subject == null) return false;

            subject.Title = newTitle;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteSubject(int id)
        {
            var subject = _context.Subjects.Find(id);
            if (subject == null) return false;

            _context.Subjects.Remove(subject);
            _context.SaveChanges();
            return true;
        }

        public bool SubjectExists(int subjectId)
        {
            return _context.Subjects.Any(s => s.Id == subjectId);
        }
        #endregion

        #region GradesOperations
        public Grade AddGrade(int studentId, int subjectId, int value)
        {
            var student = _context.Students.Find(studentId);
            var subject = _context.Subjects.Find(subjectId);

            if (student == null || subject == null)
                throw new ArgumentException("Студент или предмет не найден");

            var grade = new Grade
            {
                Value = value,
                StudentId = studentId,
                SubjectId = subjectId
            };
            _context.Grades.Add(grade);
            _context.SaveChanges();
            return grade;
        }

        public List<GradeWithSubject> GetGradesWithSubjects(int studentId)
        {
            return _context.Grades
                .Where(g => g.StudentId == studentId)
                .Include(g => g.Subject)
                .Select(g => new GradeWithSubject(
                    g.Id,
                    g.Value,
                    g.Subject.Title
                ))
                .ToList();
        }

        public bool UpdateGrade(int gradeId, int newValue)
        {
            var grade = _context.Grades.Find(gradeId);
            if (grade == null) return false;

            grade.Value = newValue;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteGrade(int gradeId)
        {
            var grade = _context.Grades.Find(gradeId);
            if (grade == null) return false;

            _context.Grades.Remove(grade);
            _context.SaveChanges();
            return true;
        }

        public double GetAverageGradeForStudent(int studentId)
        {
            return _context.Grades
                .Where(g => g.StudentId == studentId)
                .Average(g => (double?)g.Value) ?? 0;
        }

        public double GetAverageGradeForStudentBySubject(int studentId, int subjectId)
        {
            return _context.Grades
                .Where(g => g.StudentId == studentId && g.SubjectId == subjectId)
                .Average(g => (double?)g.Value) ?? 0;
        }
        #endregion

        public void Dispose()
        {
            if (!_disposed)
            {
                _context.Dispose();
                _disposed = true;
            }
        }
    }
}
