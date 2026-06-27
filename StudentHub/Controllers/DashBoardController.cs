using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using StudentHub.Data;
using StudentHub.Dto;

namespace StudentHub.Controllers
{
    public class DashBoardController(UserDbContext context) : Controller
    {
        public IActionResult Index(StudentDto dto)
        {
            var students = context.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Usn = s.Usn,
                University = s.University,
                Specialization = s.Specialization,
                Gender = s.Gender
            }).ToList();
            return View(students);
        }

        public IActionResult AddStudent()
        {
            return View();
        }

        public async Task<IActionResult> CreateStudent(StudentDto dto)
        {
            if (dto == null || String.IsNullOrEmpty(dto.Gender) || String.IsNullOrEmpty(dto.Name) ||
                String.IsNullOrEmpty(dto.University) || String.IsNullOrEmpty(dto.Specialization) || String.IsNullOrEmpty(dto.Usn))
            {
                ViewBag.ErrorMessage = "Please Fill all the Details Correctly";
                return View("AddStudent");
            }
            var ExistingData = await context.Students.FirstOrDefaultAsync(s => s.Usn == dto.Usn);
            if (ExistingData == null) {
                Student student = new Student
                {
                    Name = dto.Name,
                    Usn = dto.Usn,
                    University = dto.University,
                    Specialization = dto.Specialization,
                    Gender = dto.Gender
                };
                context.Students.Add(student);
                await context.SaveChangesAsync();
                TempData["ErrorMessage"] = "Successfully Added Student";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ErrorMessage = "Student with this USN already exists.";
                return View("AddStudent");
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await context.Students.FindAsync(id);
            context.Students.Remove(student);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = context.Students
                .Where(x => x.Id == id)
                .Select(x => new Student
                {
                    Id = x.Id,
                    Name = x.Name,
                    Usn = x.Usn,
                    University = x.University,
                    Specialization = x.Specialization,
                    Gender = x.Gender
                })
                .FirstOrDefault();

            if (data == null)
            {
                return NotFound();
            }

            return View("Update", data);
        }

        [HttpPost]
        public IActionResult UpdateUser(StudentDto dto)
        {
            var student = context.Students.FirstOrDefault(s => s.Id == dto.Id);

            student.Name = dto.Name;
            student.Usn = dto.Usn;
            student.University = dto.University;
            student.Specialization = dto.Specialization;
            student.Gender = dto.Gender;

            context.SaveChanges();

            TempData["SuccessMessage"] = "Student updated successfully.";

            return RedirectToAction("Index");
        }
    }
}

