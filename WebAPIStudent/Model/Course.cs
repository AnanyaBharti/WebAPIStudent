using System.ComponentModel.DataAnnotations;

namespace WebAPIStudent.Model
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int Credits { get; set; }

    


    }
}
