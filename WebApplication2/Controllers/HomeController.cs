using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class HomeController : Controller
{
    private Student[] students = new Student[]
    {
        new Student { FirstName = "John", LastName = "Doe" },
        new Student { FirstName = "Alice", LastName = "Doe" },
        new Student { FirstName = "Jane", LastName = "Doe" },
    };
    public IActionResult Index()
    {
        ViewData["Message"] = "Welcome to students list!";
        ViewBag.Title = "Students List";
        TempData["Message"] = "This is a temporary message.";
        return View(students);
    }

    
}