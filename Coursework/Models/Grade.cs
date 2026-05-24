// Models/Grade.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coursework.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }

        public int Value { get; set; }

        // Foreign Key
        public int SubjectId { get; set; }
        public int StudentId { get; set; }

        // Navigation properties
        public Subject Subject { get; set; } = null!;
        public Student Student { get; set; } = null!;
    }
}
