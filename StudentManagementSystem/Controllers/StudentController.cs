using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ApplicationDbContext _db;

        public StudentController(IStudentService studentService, ApplicationDbContext db)
        {
            _studentService = studentService;
            _db             = db;
        }

        // ── INDEX (List + Search + Filter) ──────────────────────────────────────
        public async Task<IActionResult> Index(string search, int? departmentId, StudentStatus? status)
        {
            var students = await _studentService.GetAllAsync(search, departmentId, status);

            ViewBag.Search       = search;
            ViewBag.DepartmentId = departmentId;
            ViewBag.Status       = status;
            ViewBag.Departments  = new SelectList(await _db.Departments.ToListAsync(), "DepartmentId", "Name", departmentId);

            return View(students);
        }

        // ── DETAILS ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // ── CREATE GET ───────────────────────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            await PopulateDepartmentsAsync();
            return View(new Student { EnrollmentDate = System.DateTime.Today });
        }

        // ── CREATE POST ──────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDepartmentsAsync(student.DepartmentId);
                return View(student);
            }

            if (await _studentService.EmailExistsAsync(student.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                await PopulateDepartmentsAsync(student.DepartmentId);
                return View(student);
            }

            await _studentService.CreateAsync(student);
            TempData["Success"] = $"Student {student.FullName} added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── EDIT GET ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) return NotFound();

            await PopulateDepartmentsAsync(student.DepartmentId);
            return View(student);
        }

        // ── EDIT POST ────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDepartmentsAsync(student.DepartmentId);
                return View(student);
            }

            if (await _studentService.EmailExistsAsync(student.Email, id))
            {
                ModelState.AddModelError("Email", "This email is already in use by another student.");
                await PopulateDepartmentsAsync(student.DepartmentId);
                return View(student);
            }

            await _studentService.UpdateAsync(student);
            TempData["Success"] = $"Student {student.FullName} updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── DELETE GET ───────────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // ── DELETE POST ──────────────────────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) return NotFound();

            var name = student.FullName;
            await _studentService.DeleteAsync(id);
            TempData["Success"] = $"Student {name} removed from the system.";
            return RedirectToAction(nameof(Index));
        }

        // ── SEARCH API (JSON) ────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var results = await _studentService.GetAllAsync(search: term);
            return Json(results);
        }

        // ── PRIVATE ─────────────────────────────────────────────────────────────
        private async Task PopulateDepartmentsAsync(int? selected = null) =>
            ViewBag.DepartmentId = new SelectList(
                await _db.Departments.ToListAsync(),
                "DepartmentId", "Name", selected);
    }
}
