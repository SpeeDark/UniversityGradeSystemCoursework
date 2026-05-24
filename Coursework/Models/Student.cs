// Models/Student.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coursework.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = String.Empty;
        public string MidName { get; set; } = String.Empty;
        public string LastName { get; set; } = String.Empty;
        
        // Foreign Key
        public int GroupId { get; set; }

        // Navigation properties
        public Group Group { get; set; } = null!;

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        
        public string FullName() => $"{Name} {MidName} {LastName}";
    }
}
