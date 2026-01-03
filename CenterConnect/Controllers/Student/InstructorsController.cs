using CenterConnect.Data.Repositories.Interfaces;
using CenterConnect.Data.Repositories.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CenterConnect.Controllers.Student
{
    [Authorize(Roles = "Student")]
    [Route("Student/[controller]")]
    //[Area("Student")]
    public class InstructorsController : Controller
    {
        private readonly IStudentService _studentService;

        public InstructorsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var instructors = await _studentService.GetInstructorsAsync();
            return View(instructors);
        }
    }
}