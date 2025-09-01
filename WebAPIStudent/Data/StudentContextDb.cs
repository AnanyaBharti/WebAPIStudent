using Microsoft.EntityFrameworkCore;
using WebAPIStudent.Model;

namespace WebAPIStudent.Data
{
    public class StudentContextDb:DbContext
    {
        public StudentContextDb(DbContextOptions<StudentContextDb> options) : base(options)
        {
        }
        protected StudentContextDb()
        {
        }
        public DbSet<WebAPIStudent.Model.Student> Students { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<WebAPIStudent.Model.Enrollment>().ToTable("Enrollment");
            modelBuilder.Entity<WebAPIStudent.Model.Student>().ToTable("Student");
            modelBuilder.Entity<WebAPIStudent.Model.Course>().ToTable("Course");
        }
        public DbSet<WebAPIStudent.Model.Course> Course { get; set; } = default!;
        public DbSet<WebAPIStudent.Model.Enrollment> Enrollment { get; set; } = default!;
    }
}
