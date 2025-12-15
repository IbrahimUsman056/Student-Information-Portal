using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class Student
    {
        [Key]
        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string? StudentName { get; set; }

        [Required]
        [StringLength(30)]
        public string? Department { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }
    }
}
