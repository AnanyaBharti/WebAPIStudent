using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentFrontend.Service;
using StudentFrontend.Model;

namespace StudentFrontend.Pages.Student
{
    public class CreateModel : PageModel
    {
        private readonly StudentService _studentService;

        public CreateModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public StudentFrontend.Model.Student StudentModel { get; set; } = new StudentFrontend.Model.Student();
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (StudentModel != null)
            {
                await _studentService.AddStudent(StudentModel);
            }

            return RedirectToPage("StudentList");
        }
    }
}

