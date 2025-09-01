using System.ComponentModel.DataAnnotations;

namespace StudentFrontend.Model
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int StudentId { get; set; }
        [Required]
        public int CourseId { get; set; }
        [Required]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        //Navigation properties
        public virtual Student? Student { get; set; }
        public virtual Course? Course { get; set; }
        public int EnrollmentId { get; internal set; }
    }
}
