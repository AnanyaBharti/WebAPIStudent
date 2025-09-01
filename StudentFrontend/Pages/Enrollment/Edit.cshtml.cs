using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentFrontend.Service;
using StudentFrontend.Model;


namespace StudentFrontend.Pages.Enrollment
{
    public class EditModel : PageModel
    {
        private readonly EnrollmentService _enrollmentService;
        private readonly StudentService _studentService;
        private readonly CourseService _courseService;

        public EditModel(EnrollmentService enrollmentService,
                         StudentService studentService,
                         CourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
        }

        [BindProperty]
        public StudentFrontend.Model.Enrollment Enrollment { get; set; }

        public SelectList Students { get; set; } = default!;
        public SelectList Courses { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var enrollment = await _enrollmentService.GetEnrollmentById(id);
            if (enrollment == null) return RedirectToPage("EnrollmentList");

           // Enrollment = enrollment;
            Students = new SelectList(await _studentService.GetStudents(), "StudentId", "Name");
            Courses = new SelectList(await _courseService.GetCourses(), "CourseId", "Title");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Students = new SelectList(await _studentService.GetStudents(), "StudentId", "Name");
                Courses = new SelectList(await _courseService.GetCourses(), "CourseId", "Title");
                return Page();
            }

            await _enrollmentService.UpdateEnrollmentAsync(Enrollment.EnrollmentId, Enrollment);
            return RedirectToPage("EnrollmentList");
        }
    }
}