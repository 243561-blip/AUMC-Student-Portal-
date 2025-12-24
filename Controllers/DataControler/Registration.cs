using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Models.Data;
using System.Linq;

namespace MyMvcApp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly PortalDbContext _context;

        public RegistrationController(PortalDbContext context)
        {
            _context = context;
        }

        // ================= REGISTER =================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(StudentInformation student)
        {
            if (ModelState.IsValid)
            {
                _context.StudentInformation.Add(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(ViewAll));
            }
            return View(student);
        }

        // ================= VIEW ALL =================

        public IActionResult ViewAll()
        {
            var students = _context.StudentInformation.ToList();
            return View(students);
        }

        // ================= UPDATE =================

        [HttpGet]
        public IActionResult Update(int id)
        {
            var student = _context.StudentInformation.Find(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(StudentInformation student)
        {
            if (ModelState.IsValid)
            {
                _context.StudentInformation.Update(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(ViewAll));
            }
            return View(student);
        }

        // ================= DELETE =================

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _context.StudentInformation.Find(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.StudentInformation.Find(id);
            if (student == null)
                return NotFound();

            _context.StudentInformation.Remove(student);
            _context.SaveChanges();
            return RedirectToAction(nameof(ViewAll));
        }

        // ================= SEARCH =================

        public IActionResult Search(string searchTerm)
        {
            var result = _context.StudentInformation
                .Where(s =>
                    s.FirstName.Contains(searchTerm) ||
                    s.LastName.Contains(searchTerm) ||
                    s.CNIC.Contains(searchTerm))
                .ToList();

            return View("ViewAll", result);
        }
    }
}
