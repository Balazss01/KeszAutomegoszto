using Automegoszto.Data;
using Automegoszto.Models;
using Automegoszto.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Automegoszto.Controllers
{
    public class FeladatokController : Controller
    {
        private readonly AutomegosztoContext _context;

        public FeladatokController(AutomegosztoContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Feladat2()
        {
            var results = _context.Autok
                .Where(a => a.Uj == true && a.Meghajtas == "elektromos")
                .OrderBy(a => a.Rendszam)
                .Select(a => a.Rendszam);

            return View(results);
        }
        public IActionResult Feladat3()
        {
            DateTime idopont = new DateTime(2018, 6, 20, 22, 30, 0);

            var results = _context.Set<Feladat3ViewModel>()
                .FromSqlRaw(@"
            SELECT DISTINCT a.rendszam AS Rendszam
            FROM autok a
            JOIN berlesek b ON a.id = b.autoid
            WHERE TIMESTAMP(b.datum, b.tol) <= {0}
              AND TIMESTAMP(b.datum, b.ig) >= {0}
        ", idopont)
                .ToList();

            return View(results);
        }
        public IActionResult Feladat4()
        {
            var results = _context.Berlesek
                .GroupBy(b => b.Auto.Rendszam)
                .Select(g => new Feladat4ViewModel
                {
                    Rendszam = g.Key,
                    OsszesTav = (int)g.Sum(b => b.Tav)
                })
                .OrderByDescending(x => x.OsszesTav)
                .ToList();

            return View(results);
        }
        public IActionResult Feladat5()
        {
            var elsoNap = _context.Berlesek.Min(b => b.Datum);
            var utolsoNap = _context.Berlesek.Max(b => b.Datum);

            var eredmeny = new
            {
                ElsoNap = elsoNap,
                UtolsoNap = utolsoNap
            };

            return View(eredmeny);
        }
        public IActionResult Feladat6()
        {
            var elektromosDb = _context.Autok.Count(a => a.Meghajtas == "elektromos");
            var hibridDb = _context.Autok.Count(a => a.Meghajtas == "hibrid");

            string tobb = elektromosDb >= hibridDb ? "elektromos" : "hibrid";

            return Content(tobb); // Egyszerűen visszaadja a szót
        }









    }
}
