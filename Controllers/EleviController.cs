using Microsoft.AspNetCore.Mvc;
using GestionareElevi.Models;
using System.Collections.Generic;
using System.Linq;

namespace GestionareElevi.Controllers
{
    public class EleviController : Controller
    {
        private static List<Elev> elevi = new List<Elev>
        {
            new Elev { Id = 1, Nume = "Popescu", Prenume = "Maria", Grupa = "P-2311" },
            new Elev { Id = 2, Nume = "Rusu", Prenume = "Andrei", Grupa = "P-2311" },
            new Elev { Id = 3, Nume = "Munteanu", Prenume = "Elena", Grupa = "P-2312" },
            new Elev { Id = 4, Nume = "Ciobanu", Prenume = "Alexandru", Grupa = "P-2312" },
            new Elev { Id = 5, Nume = "Moraru", Prenume = "Diana", Grupa = "P-2313" }
        };

        public IActionResult Index()
        {
            ViewBag.Titlu = "Lista elevilor";
            return View(elevi);
        }
        public IActionResult Detalii(int id)
{
    var elev = elevi.FirstOrDefault(e => e.Id == id);

    if (elev == null)
    {
        return NotFound();
    }

    return View(elev);
}
    }
}