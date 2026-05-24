// Models/Group.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coursework.Models
{
    public class Group
    {
        [Key]
        public int Id { get; set; }

        public int CourseNumber { get; set; }
        
        public string GroupDesignation { get; set; } = String.Empty;

        // Navigation properties
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
