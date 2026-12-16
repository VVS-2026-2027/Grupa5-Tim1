using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakuraWeb.Data;
using SakuraWeb.Models;

namespace SakuraWeb.Controllers
{
    public class AnketaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnketaController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        // GET: Anketa
        public async Task<IActionResult> Index()
        {
            var pitanja = await _context.pitanja
                .Include(p => p.odgovori)
                .OrderBy(p => p.id)
                .ToListAsync();

            return View(pitanja);
        }

        // GET: Anketa/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anketa = await _context.ankete
                .Include(a => a.korisnik)
                .FirstOrDefaultAsync(m => m.id == id);
            if (anketa == null)
            {
                return NotFound();
            }

            return View(anketa);
        }

        // GET: Anketa/Create
        public IActionResult Create()
        {
            ViewData["korisnikId"] = new SelectList(_context.korisnici, "id", "id");
            return View();
        }

        // POST: Anketa/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,poeni,vrijemePopunjavanja,korisnikId")] Anketa anketa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(anketa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["korisnikId"] = new SelectList(_context.korisnici, "id", "id", anketa.korisnikId);
            return View(anketa);
        }

        // GET: Anketa/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anketa = await _context.ankete.FindAsync(id);
            if (anketa == null)
            {
                return NotFound();
            }
            ViewData["korisnikId"] = new SelectList(_context.korisnici, "id", "id", anketa.korisnikId);
            return View(anketa);
        }

        // POST: Anketa/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,poeni,vrijemePopunjavanja,korisnikId")] Anketa anketa)
        {
            if (id != anketa.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(anketa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnketaExists(anketa.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["korisnikId"] = new SelectList(_context.korisnici, "id", "id", anketa.korisnikId);
            return View(anketa);
        }

        // GET: Anketa/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anketa = await _context.ankete
                .Include(a => a.korisnik)
                .FirstOrDefaultAsync(m => m.id == id);
            if (anketa == null)
            {
                return NotFound();
            }

            return View(anketa);
        }

        // POST: Anketa/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var anketa = await _context.ankete.FindAsync(id);
            if (anketa != null)
            {
                _context.ankete.Remove(anketa);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnketaExists(int id)
        {
            return _context.ankete.Any(e => e.id == id);
        }

        // GET: Anketa/Popuni - prikazuje anketu sa pitanjima iz baze
        public async Task<IActionResult> Popuni()
        {
            var pitanja = await _context.pitanja
                .Include(p => p.odgovori)
                .OrderBy(p => p.id)
                .ToListAsync();

            return View(pitanja);
        }

        // POST: Anketa/Preporuka - racuna preporuku na osnovu odabranih odgovora
        [HttpPost]
        public async Task<IActionResult> Preporuka([FromBody] List<int> odgovorIds)
        {
            if (odgovorIds is null || odgovorIds.Any(id => id <= 0))
            {
                return BadRequest("Odabrani odgovori nisu ispravni.");
            }

            var odgovori = await _context.odgovori
                .Where(odgovor => odgovorIds.Contains(odgovor.id))
                .ToListAsync();

            long ukupnoBodova = 0;

            foreach (var odgovor in odgovori)
            {
                ukupnoBodova += odgovor.poeni;
            }

            var proizvodi = await _context.proizvodi.ToListAsync();
            Proizvod? sampon = null;
            Proizvod? regenerator = null;
            Proizvod? maskaUlje = null;

            var najmanjaRazlikaSampon = long.MaxValue;
            var najmanjaRazlikaRegenerator = long.MaxValue;
            var najmanjaRazlikaMaskaUlje = long.MaxValue;

            foreach (var proizvod in proizvodi)
            {
                var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);

                if (proizvod.kategorija == KategorijaProizvoda.Šampon)
                {
                    if (razlika < najmanjaRazlikaSampon)
                    {
                        sampon = proizvod;
                        najmanjaRazlikaSampon = razlika;
                    }
                }
                else if (proizvod.kategorija == KategorijaProizvoda.Regenerator)
                {
                    if (razlika < najmanjaRazlikaRegenerator)
                    {
                        regenerator = proizvod;
                        najmanjaRazlikaRegenerator = razlika;
                    }
                }
                else if (proizvod.kategorija == KategorijaProizvoda.Maska ||
                         proizvod.kategorija == KategorijaProizvoda.Ulje)
                {
                    if (razlika < najmanjaRazlikaMaskaUlje)
                    {
                        maskaUlje = proizvod;
                        najmanjaRazlikaMaskaUlje = razlika;
                    }
                }
            }

            var preporuke = new List<object?>
            {
                sampon == null ? null : new { id = sampon.id, naziv = sampon.naziv, slika = sampon.slikaPutanja },
                regenerator == null ? null : new { id = regenerator.id, naziv = regenerator.naziv, slika = regenerator.slikaPutanja },
                maskaUlje == null ? null : new { id = maskaUlje.id, naziv = maskaUlje.naziv, slika = maskaUlje.slikaPutanja }
            }.Where(preporuka => preporuka != null);

            return Json(preporuke);
        }

        [NonAction]
        public async Task<IActionResult> Preporuka1(List<int> odgovorIds)
        {
            if (odgovorIds is null)
            {
                return BadRequest("Odabrani odgovori nisu ispravni.");
            }

            for (var i = 0; i < odgovorIds.Count; i++)
            {
                if (odgovorIds[i] <= 0)
                {
                    return BadRequest("Odabrani odgovori nisu ispravni.");
                }
            }

            var odgovori = await _context.odgovori
                .Where(odgovor => odgovorIds.Contains(odgovor.id))
                .AsNoTracking()
                .ToListAsync();

            long ukupnoBodova = 0;

            foreach (var odgovor in odgovori)
            {
                ukupnoBodova += odgovor.poeni;
            }

            var proizvodi = await _context.proizvodi
                .AsNoTracking()
                .ToListAsync();
            Proizvod? sampon = null;
            Proizvod? regenerator = null;
            Proizvod? maskaUlje = null;

            var najmanjaRazlikaSampon = long.MaxValue;
            var najmanjaRazlikaRegenerator = long.MaxValue;
            var najmanjaRazlikaMaskaUlje = long.MaxValue;

            foreach (var proizvod in proizvodi)
            {
                var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);

                if (proizvod.kategorija == KategorijaProizvoda.Šampon)
                {
                    if (razlika < najmanjaRazlikaSampon)
                    {
                        sampon = proizvod;
                        najmanjaRazlikaSampon = razlika;
                    }
                }
                else if (proizvod.kategorija == KategorijaProizvoda.Regenerator)
                {
                    if (razlika < najmanjaRazlikaRegenerator)
                    {
                        regenerator = proizvod;
                        najmanjaRazlikaRegenerator = razlika;
                    }
                }
                else if (proizvod.kategorija == KategorijaProizvoda.Maska ||
                         proizvod.kategorija == KategorijaProizvoda.Ulje)
                {
                    if (razlika < najmanjaRazlikaMaskaUlje)
                    {
                        maskaUlje = proizvod;
                        najmanjaRazlikaMaskaUlje = razlika;
                    }
                }
            }

            var preporuke = new List<object?>
            {
                sampon == null ? null : new { id = sampon.id, naziv = sampon.naziv, slika = sampon.slikaPutanja },
                regenerator == null ? null : new { id = regenerator.id, naziv = regenerator.naziv, slika = regenerator.slikaPutanja },
                maskaUlje == null ? null : new { id = maskaUlje.id, naziv = maskaUlje.naziv, slika = maskaUlje.slikaPutanja }
            }.Where(preporuka => preporuka != null);

            return Json(preporuke);
        }

        [NonAction]
        public async Task<IActionResult> Preporuka2(List<int> odgovorIds)
        {
            if (odgovorIds is null)
            {
                return BadRequest("Odabrani odgovori nisu ispravni.");
            }

            for (var i = 0; i < odgovorIds.Count; i++)
            {
                if (odgovorIds[i] <= 0)
                {
                    return BadRequest("Odabrani odgovori nisu ispravni.");
                }
            }

            var odgovori = await _context.odgovori
                .Where(odgovor => odgovorIds.Contains(odgovor.id))
                .AsNoTracking()
                .ToListAsync();

            long ukupnoBodova = 0;
            foreach (var odgovor in odgovori)
            {
                ukupnoBodova += odgovor.poeni;
            }

            var proizvodi = await _context.proizvodi
                .AsNoTracking()
                .ToListAsync();
            Proizvod? sampon = null;
            Proizvod? regenerator = null;
            Proizvod? maskaUlje = null;

            var najmanjaRazlikaSampon = long.MaxValue;
            var najmanjaRazlikaRegenerator = long.MaxValue;
            var najmanjaRazlikaMaskaUlje = long.MaxValue;

            foreach (var proizvod in proizvodi)
            {
                switch (proizvod.kategorija)
                {
                    case KategorijaProizvoda.Šampon:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaSampon)
                        {
                            sampon = proizvod;
                            najmanjaRazlikaSampon = razlika;
                        }
                        break;
                    }
                    case KategorijaProizvoda.Regenerator:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaRegenerator)
                        {
                            regenerator = proizvod;
                            najmanjaRazlikaRegenerator = razlika;
                        }
                        break;
                    }
                    case KategorijaProizvoda.Maska:
                    case KategorijaProizvoda.Ulje:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaMaskaUlje)
                        {
                            maskaUlje = proizvod;
                            najmanjaRazlikaMaskaUlje = razlika;
                        }
                        break;
                    }
                }
            }

            var preporuke = new List<object?>
            {
                sampon == null ? null : new { id = sampon.id, naziv = sampon.naziv, slika = sampon.slikaPutanja },
                regenerator == null ? null : new { id = regenerator.id, naziv = regenerator.naziv, slika = regenerator.slikaPutanja },
                maskaUlje == null ? null : new { id = maskaUlje.id, naziv = maskaUlje.naziv, slika = maskaUlje.slikaPutanja }
            }.Where(preporuka => preporuka != null);

            return Json(preporuke);
        }

        [NonAction]
        public async Task<IActionResult> Preporuka3(List<int> odgovorIds)
        {
            if (HasInvalidAnswerIds(odgovorIds))
            {
                return BadRequest("Odabrani odgovori nisu ispravni.");
            }

            var ukupnoBodova = await CalculateTotalPointsAsync(odgovorIds);
            var preporuke = await FindRecommendationsAsync(ukupnoBodova);

            return Json(preporuke);
        }

        private static bool HasInvalidAnswerIds(List<int>? odgovorIds)
        {
            if (odgovorIds is null)
            {
                return true;
            }

            for (var i = 0; i < odgovorIds.Count; i++)
            {
                if (odgovorIds[i] <= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private async Task<long> CalculateTotalPointsAsync(List<int> odgovorIds)
        {
            var odgovori = await _context.odgovori
                .Where(odgovor => odgovorIds.Contains(odgovor.id))
                .AsNoTracking()
                .ToListAsync();

            long ukupnoBodova = 0;
            foreach (var odgovor in odgovori)
            {
                ukupnoBodova += odgovor.poeni;
            }

            return ukupnoBodova;
        }

        private async Task<List<object>> FindRecommendationsAsync(long ukupnoBodova)
        {
            var proizvodi = await _context.proizvodi
                .AsNoTracking()
                .ToListAsync();
            Proizvod? sampon = null;
            Proizvod? regenerator = null;
            Proizvod? maskaUlje = null;

            var najmanjaRazlikaSampon = long.MaxValue;
            var najmanjaRazlikaRegenerator = long.MaxValue;
            var najmanjaRazlikaMaskaUlje = long.MaxValue;

            foreach (var proizvod in proizvodi)
            {
                switch (proizvod.kategorija)
                {
                    case KategorijaProizvoda.Šampon:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaSampon)
                        {
                            sampon = proizvod;
                            najmanjaRazlikaSampon = razlika;
                        }
                        break;
                    }
                    case KategorijaProizvoda.Regenerator:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaRegenerator)
                        {
                            regenerator = proizvod;
                            najmanjaRazlikaRegenerator = razlika;
                        }
                        break;
                    }
                    case KategorijaProizvoda.Maska:
                    case KategorijaProizvoda.Ulje:
                    {
                        var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);
                        if (razlika < najmanjaRazlikaMaskaUlje)
                        {
                            maskaUlje = proizvod;
                            najmanjaRazlikaMaskaUlje = razlika;
                        }
                        break;
                    }
                }
            }

            var preporuke = new List<object>(3);
            if (sampon != null)
            {
                preporuke.Add(new { id = sampon.id, naziv = sampon.naziv, slika = sampon.slikaPutanja });
            }
            if (regenerator != null)
            {
                preporuke.Add(new { id = regenerator.id, naziv = regenerator.naziv, slika = regenerator.slikaPutanja });
            }
            if (maskaUlje != null)
            {
                preporuke.Add(new { id = maskaUlje.id, naziv = maskaUlje.naziv, slika = maskaUlje.slikaPutanja });
            }

            return preporuke;
        }
    }
}
