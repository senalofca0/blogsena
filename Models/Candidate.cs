using System;
using System.ComponentModel.DataAnnotations;

namespace proje.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName?.ToUpper()}";

        public int Age { get; set; }
        public string SelectedCourse { get; set; } = string.Empty;

        public DateTime ApplyAt { get; set; }

        public Candidate()
        {
            ApplyAt = DateTime.Now;
        }
    }
}
