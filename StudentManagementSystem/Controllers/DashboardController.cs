using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Services;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IStudentService _studentService;

        public DashboardController(IStudentService studentService) =>
            _studentService = studentService;

        public async Task<IActionResult> Index()
        {
            var stats = await _studentService.GetDashboardStatsAsync();
            return View(stats);
        }
    }
}
