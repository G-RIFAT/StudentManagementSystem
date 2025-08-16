using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System;

namespace StudentManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentDbContext _db;

        public StudentsController(StudentDbContext db)
        {
            this._db = db;
        }

        public IActionResult Index(string? search, bool adultsOnly = false)
        {
            IQueryable<Student> query = _db.Students;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s =>
                    s.FirstName.Contains(search) || s.LastName.Contains(search));
            }

            if (adultsOnly)
            {
                query = query.Where(s => s.Age > 18);
            }

            var vm = new StudentsIndexVM
            {
                Students =  query
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ToList(),

                TotalCount =  _db.Students.Count(),
                AdultsCount =  _db.Students.Count(s => s.Age > 18),
                Search = search,
                AdultsOnly = adultsOnly
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid) return View(student);

            _db.Students.Add(student);       
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (!ModelState.IsValid) return View(student);

            _db.Update(student);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            _db.Students.Remove(student);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
