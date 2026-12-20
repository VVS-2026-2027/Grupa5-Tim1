using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Scripting.Hosting;
using Microsoft.EntityFrameworkCore;
using SakuraWeb.Data;
using SakuraWeb.Models;
using SakuraWeb.Services;

namespace SakuraWeb.Controllers
{
    public class ProizvodiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
private readonly ProizvodSearchService _searchService;

public ProizvodiController(
    ApplicationDbContext context,
    IWebHostEnvironment environment,
    ProizvodSearchService? searchService = null)
{
    _context = context;
    _environment = environment;
    _searchService =
        searchService ?? new ProizvodSearchService();
}

        // GET: Proizvodi
    public async Task<IActionResult> Index(
    string? sort,
    KategorijaProizvoda? kategorija,
    string? pretraga = null)
{
    var proizvodi =
        await _context.proizvodi.ToListAsync();

    var rezultat =
        _searchService.Search(
            proizvodi,
            pretraga,
            kategorija);

    switch (sort)
    {
        case "CijenaUzlazno":
            rezultat =
                rezultat
                    .OrderBy(p => p.cijena)
                    .ToList();
            break;

        case "CijenaSilazno":
            rezultat =
                rezultat
                    .OrderByDescending(p => p.cijena)
                    .ToList();
            break;

        case "NazivUzlazno":
            rezultat =
                rezultat
                    .OrderBy(p => p.naziv)
                    .ToList();
            break;

        case "NazivSilazno":
            rezultat =
                rezultat
                    .OrderByDescending(p => p.naziv)
                    .ToList();
            break;
    }

    ViewBag.Sort = sort;
    ViewBag.Kategorija = kategorija;
    ViewBag.Pretraga = pretraga;

    return View(rezultat);
}

        // GET: Proizvodi/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var proizvod = await _context.proizvodi
                .Include(p => p.ProizvodSastojci)
                    .ThenInclude(ps => ps.sastojak)
                //.FirstOrDefaultAsync(p => p.id == id)
                .Include(p => p.ProizvodBenefiti)
                    .ThenInclude(pb => pb.benefit)
                .FirstOrDefaultAsync(p => p.id == id);
            //var proizvod1 = await _context.proizvodi
            if (proizvod == null)
            {
                return NotFound();
            }

            ViewData["ProizvodBenefiti"] = await _context.proizvodiBenefiti
                .Where(pb => pb.proizvodId == id)
                .Include(pb => pb.benefit)
                .Select(pb => pb.benefit)
                .ToListAsync();

            /*foreach (var ps in proizvod.ProizvodSastojci)
            {
                Console.WriteLine(ps.sastojak.naziv);
            }
            foreach (var pb in proizvod.ProizvodBenefiti)
            {
                Console.WriteLine(pb.benefit.opis);
            }*/
            return View(proizvod);
        }

        // GET: Proizvodi/Create
        public IActionResult Create()
        {
            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            return View();
        }

        // POST: Proizvodi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,naziv,cijena,kategorija,volumen,slikaPutanja,poeniPr")] Proizvod proizvod, IFormFile? slika, int[]? benefitIds, int[]? sastojakIds)
        {
            if (ModelState.IsValid)
            {
                if (slika != null && slika.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "img");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slika.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await slika.CopyToAsync(stream);
                    }

                    proizvod.slikaPutanja = uniqueFileName;
                }
                _context.Add(proizvod);
                await _context.SaveChangesAsync();

                if (benefitIds != null)
                {
                    foreach (var bId in benefitIds)
                    {
                        _context.proizvodiBenefiti.Add(new ProizvodBenefit { proizvodId = proizvod.id, benefitId = bId });
                    }
                }
                if (sastojakIds != null)
                {
                    foreach (var sId in sastojakIds)
                    {
                        _context.proizvodiSastojci.Add(new ProizvodSastojak { proizvodId = proizvod.id, sastojakId = sId });
                    }
                }
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            return View(proizvod);
        }

        // Code tuning 1: isključeno automatsko otkrivanje promjena (EF Core change tracking).
        // Svi entiteti se samo dodaju (stanje Added), pa SaveChangesAsync ne mora
        // pri svakom pozivu prolaziti kroz sve praćene entitete (DetectChanges).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create1([Bind("id,naziv,cijena,kategorija,volumen,slikaPutanja,poeniPr")] Proizvod proizvod, IFormFile? slika, int[]? benefitIds, int[]? sastojakIds)
        {
            if (ModelState.IsValid)
            {
                _context.ChangeTracker.AutoDetectChangesEnabled = false;

                if (slika != null && slika.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "img");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slika.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await slika.CopyToAsync(stream);
                    }

                    proizvod.slikaPutanja = uniqueFileName;
                }
                _context.Add(proizvod);
                await _context.SaveChangesAsync();

                if (benefitIds != null)
                {
                    foreach (var bId in benefitIds)
                    {
                        _context.proizvodiBenefiti.Add(new ProizvodBenefit { proizvodId = proizvod.id, benefitId = bId });
                    }
                }
                if (sastojakIds != null)
                {
                    foreach (var sId in sastojakIds)
                    {
                        _context.proizvodiSastojci.Add(new ProizvodSastojak { proizvodId = proizvod.id, sastojakId = sId });
                    }
                }
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            return View(proizvod);
        }

        // Code tuning 2 (nadovezuje se na Create1): grupno dodavanje veza (batching).
        // Veze se prvo skupe u liste unaprijed poznatog kapaciteta, pa se u kontekst
        // dodaju jednim pozivom AddRange umjesto zasebnog Add poziva za svaku vezu.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create2([Bind("id,naziv,cijena,kategorija,volumen,slikaPutanja,poeniPr")] Proizvod proizvod, IFormFile? slika, int[]? benefitIds, int[]? sastojakIds)
        {
            if (ModelState.IsValid)
            {
                _context.ChangeTracker.AutoDetectChangesEnabled = false;

                if (slika != null && slika.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "img");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slika.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await slika.CopyToAsync(stream);
                    }

                    proizvod.slikaPutanja = uniqueFileName;
                }
                _context.Add(proizvod);
                await _context.SaveChangesAsync();

                if (benefitIds != null)
                {
                    var noviBenefiti = new List<ProizvodBenefit>(benefitIds.Length);
                    foreach (var bId in benefitIds)
                    {
                        noviBenefiti.Add(new ProizvodBenefit { proizvodId = proizvod.id, benefitId = bId });
                    }
                    _context.proizvodiBenefiti.AddRange(noviBenefiti);
                }
                if (sastojakIds != null)
                {
                    var noviSastojci = new List<ProizvodSastojak>(sastojakIds.Length);
                    foreach (var sId in sastojakIds)
                    {
                        noviSastojci.Add(new ProizvodSastojak { proizvodId = proizvod.id, sastojakId = sId });
                    }
                    _context.proizvodiSastojci.AddRange(noviSastojci);
                }
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            return View(proizvod);
        }

        // Code tuning 3 (nadovezuje se na Create2): oslobađanje praćenih entiteta nakon
        // prvog spremanja. Proizvod je već spremljen i potreban je samo njegov id, pa se
        // ChangeTracker.Clear() poziva prije dodavanja veza; drugi SaveChangesAsync tako
        // obrađuje samo nove veze, a ne i proizvod koji se više ne mijenja.
        // Refaktoring: guard clause umjesto ugniježđenog bloka, a upload slike, dodavanje
        // veza i priprema podataka za formu izdvojeni su u zasebne metode.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create3([Bind("id,naziv,cijena,kategorija,volumen,slikaPutanja,poeniPr")] Proizvod proizvod, IFormFile? slika, int[]? benefitIds, int[]? sastojakIds)
        {
            if (!ModelState.IsValid)
            {
                PripremiPodatkeZaFormu();
                return View(proizvod);
            }

            _context.ChangeTracker.AutoDetectChangesEnabled = false;

            await SacuvajSlikuAsync(proizvod, slika);
            _context.Add(proizvod);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            DodajBenefite(proizvod.id, benefitIds);
            DodajSastojke(proizvod.id, sastojakIds);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private const string FolderSlika = "img";

        // Sprema poslanu sliku u wwwroot/img pod jedinstvenim imenom i upisuje ime u proizvod.
        private async Task SacuvajSlikuAsync(Proizvod proizvod, IFormFile? slika)
        {
            if (slika == null || slika.Length == 0)
            {
                return;
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, FolderSlika);
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slika.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await slika.CopyToAsync(stream);
            }

            proizvod.slikaPutanja = uniqueFileName;
        }

        // Dodaje veze proizvod-benefit jednim AddRange pozivom (tuning tehnika 2).
        private void DodajBenefite(int proizvodId, int[]? benefitIds)
        {
            if (benefitIds == null)
            {
                return;
            }

            var noviBenefiti = new List<ProizvodBenefit>(benefitIds.Length);
            foreach (var bId in benefitIds)
            {
                noviBenefiti.Add(new ProizvodBenefit { proizvodId = proizvodId, benefitId = bId });
            }
            _context.proizvodiBenefiti.AddRange(noviBenefiti);
        }

        // Dodaje veze proizvod-sastojak jednim AddRange pozivom (tuning tehnika 2).
        private void DodajSastojke(int proizvodId, int[]? sastojakIds)
        {
            if (sastojakIds == null)
            {
                return;
            }

            var noviSastojci = new List<ProizvodSastojak>(sastojakIds.Length);
            foreach (var sId in sastojakIds)
            {
                noviSastojci.Add(new ProizvodSastojak { proizvodId = proizvodId, sastojakId = sId });
            }
            _context.proizvodiSastojci.AddRange(noviSastojci);
        }

        // Puni liste benefita i sastojaka potrebne za prikaz forme.
        private void PripremiPodatkeZaFormu()
        {
            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
        }

        // GET: Proizvodi/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
        
            var proizvod = await _context.proizvodi
                .Include(p => p.ProizvodSastojci)
                .FirstOrDefaultAsync(p => p.id == id);
        
            if (proizvod == null)
            {
                return NotFound();
            }
        
            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            ViewData["SelectedBenefitIds"] = await _context.proizvodiBenefiti
                .Where(pb => pb.proizvodId == id).Select(pb => pb.benefitId).ToListAsync();
            ViewData["SelectedSastojakIds"] = await _context.proizvodiSastojci
                .Where(ps => ps.proizvodId == id).Select(ps => ps.sastojakId).ToListAsync();
        
            return View(proizvod);
        }
        
        // POST: Proizvodi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,naziv,cijena,kategorija,volumen,poeniPr")] Proizvod proizvod, IFormFile? slika, int[]? benefitIds, int[]? sastojakIds)
        {
            if (id != proizvod.id)
            {
                return NotFound();
            }
        
            if (ModelState.IsValid)
            {
                try
                {
                    var postojeci = await _context.proizvodi.FindAsync(id);
                    if (postojeci == null)
                    {
                        return NotFound();
                    }
        
                    postojeci.naziv = proizvod.naziv;
                    postojeci.cijena = proizvod.cijena;
                    postojeci.kategorija = proizvod.kategorija;
                    postojeci.volumen = proizvod.volumen;
                    postojeci.poeniPr = proizvod.poeniPr;
        
                    if (slika != null && slika.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_environment.WebRootPath, "img");
                        Directory.CreateDirectory(uploadsFolder);
        
                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(slika.FileName);
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await slika.CopyToAsync(stream);
                        }
        
                        postojeci.slikaPutanja = uniqueFileName;
                    }
        
                    // Update Benefiti veze
                    var postojeceBenefiti = _context.proizvodiBenefiti.Where(pb => pb.proizvodId == id);
                    _context.proizvodiBenefiti.RemoveRange(postojeceBenefiti);
                    await _context.SaveChangesAsync(); // flush removal, detach tracked entities
                    
                    if (benefitIds != null)
                    {
                        foreach (var bId in benefitIds)
                        {
                            _context.proizvodiBenefiti.Add(new ProizvodBenefit { proizvodId = id, benefitId = bId });
                        }
                    }
                    await _context.SaveChangesAsync();
                    
                    // Update Sastojci veze
                    var postojeciSastojci = _context.proizvodiSastojci.Where(ps => ps.proizvodId == id);
                    _context.proizvodiSastojci.RemoveRange(postojeciSastojci);
                    await _context.SaveChangesAsync(); // flush removal, detach tracked entities
                    
                    if (sastojakIds != null)
                    {
                        foreach (var sId in sastojakIds)
                        {
                            _context.proizvodiSastojci.Add(new ProizvodSastojak { proizvodId = id, sastojakId = sId });
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProizvodExists(proizvod.id))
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
        
            ViewData["Benefiti"] = _context.benefiti.ToList();
            ViewData["Sastojci"] = _context.sastojci.ToList();
            ViewData["SelectedBenefitIds"] = benefitIds?.ToList() ?? new List<int>();
            ViewData["SelectedSastojakIds"] = sastojakIds?.ToList() ?? new List<int>();
            return View(proizvod);
        }


        // GET: Proizvodi/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proizvod = await _context.proizvodi
                .FirstOrDefaultAsync(m => m.id == id);
            if (proizvod == null)
            {
                return NotFound();
            }

            return View(proizvod);
        }

        // POST: Proizvodi/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proizvod = await _context.proizvodi.FindAsync(id);
            if (proizvod != null)
            {
                _context.proizvodi.Remove(proizvod);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProizvodExists(int id)
        {
            return _context.proizvodi.Any(e => e.id == id);
        }
    }
}
