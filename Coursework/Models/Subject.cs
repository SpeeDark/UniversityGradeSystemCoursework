// Models/Subject.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coursework.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = String.Empty;

        // Navigation properties
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
