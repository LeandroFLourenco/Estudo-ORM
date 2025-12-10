using ChicoMVC.Context;
using ChicoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChicoMVC.Controllers
{
    public class TutorController : Controller
    {
        private readonly ChicoContext _context;

        public TutorController(ChicoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var listaTutores = _context.Tutor.Include(x => x.Pet).ToList();
            return View(listaTutores);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Pets = new SelectList(
               _context.Pets.ToList(),  // Sua lista de pets
               "Id",                   // Value
               "NomePet"              // Texto exibido
   );
            return View();
        }

        [HttpPost]
        public IActionResult Create(Tutor tutor)
        {
            _context.Add(tutor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
