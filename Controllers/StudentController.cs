using Microsoft.AspNetCore.Mvc;
using GestionareElevi.Models;
using System.Collections.Generic;
using System.Linq;

namespace GestionareElevi.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> studenti = new List<Student>
        {
            new Student { Id = 1, Nume = "Popescu", Prenume = "Maria", Varsta = 18, Email = "maria@example.com", Grupa = "P-2311" },
            new Student { Id = 2, Nume = "Rusu", Prenume = "Andrei", Varsta = 19, Email = "andrei@example.com", Grupa = "P-2311" },
            new Student { Id = 3, Nume = "Munteanu", Prenume = "Elena", Varsta = 18, Email = "elena@example.com", Grupa = "P-2312" },
            new Student { Id = 4, Nume = "Ciobanu", Prenume = "Alexandru", Varsta = 20, Email = "alexandru@example.com", Grupa = "P-2312" },
            new Student { Id = 5, Nume = "Moraru", Prenume = "Diana", Varsta = 19, Email = "diana@example.com", Grupa = "P-2313" }
        };

        public IActionResult Index()
        {
            return View(studenti);
        }

        public IActionResult Details(int id)
        {
            var student = studenti.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
    }
}