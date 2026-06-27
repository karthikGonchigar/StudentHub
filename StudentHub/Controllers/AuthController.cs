using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHub.Data;
using StudentHub.Dto;
using StudentHub.Models;

namespace StudentHub.Controllers
{
    public class AuthController(UserDbContext context) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (dto.email == null || String.IsNullOrEmpty(dto.email)|| String.IsNullOrEmpty(dto.password) 
                || String.IsNullOrEmpty(dto.name) || String.IsNullOrEmpty(dto.number))
            {
                ViewBag.ErrorMessage = "Please Fill all the Details Correctly";
                return View ("Register");
            }
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.email == dto.email);

            if(existingUser == null)
            {
                var user = new User
                {
                    name = dto.name,
                    email = dto.email,
                    password = dto.password,
                    number = dto.number
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();
                ViewBag.ErrorMessage = "Successfull Registerd Please Login";
                return View("Register");
            }
            TempData["ErrorMessage"] = "User already exists. Please login.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            if(dto == null || String.IsNullOrEmpty(dto.email) || String.IsNullOrEmpty(dto.password))
            {
                ViewBag.ErrorMessage = "Please Fill all the deatils";
                return View("Login");
            }
            var ExistingUser = await context.Users.FirstOrDefaultAsync(u => u.email == dto.email);
            if(ExistingUser != null)
            {
                if(ExistingUser.password == dto.password)
                {
                    return RedirectToAction("Index", "DashBoard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Password is incorrect";
                    return View("Login");
                }
            }
            ViewBag.ErrorMessage = "User not exist Please Register";
            return View("Login");
        }
    }
}

