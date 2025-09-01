using System.ComponentModel.DataAnnotations;

namespace StudentFrontend.Model
{
    public class Student
    {


        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Address { get; set; } = string.Empty;


        [Required]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now; // Added this property
    }
}
