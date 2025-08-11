using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EPharmacy.Models;

namespace EPharmacy.Controllers
{
    public class AdmMedicines : Controller
    {
        private readonly DbEpharmacyContext _context;

        public AdmMedicines(DbEpharmacyContext context)
        {
            _context = context;
        }

        // GET: AdmMedicines
        public async Task<IActionResult> Index()
        {
            var dbEpharmacyContext = _context.Medicines.Include(m => m.CategoryF).Include(m => m.CompanyF);
            return View(await dbEpharmacyContext.ToListAsync());
        }

        // GET: AdmMedicines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicine = await _context.Medicines
                .Include(m => m.CategoryF)
                .Include(m => m.CompanyF)
                .FirstOrDefaultAsync(m => m.MedicineId == id);
            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        // GET: AdmMedicines/Create
        public IActionResult Create()
        {
            ViewData["CategoryFid"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            ViewData["CompanyFid"] = new SelectList(_context.Companies, "CompanyId", "CompanyName");
            return View();
        }

        // POST: AdmMedicines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Medicine medicine,IFormFile pic)
        {
            string FileName = Path.GetFileName(pic.FileName);
            string Ext = Path.GetExtension(pic.FileName);
                        if (Ext.ToLower() == ".jpg" || Ext == ".png" || Ext == ".bap" || Ext == ".jpeg" || Ext == ".tiff" || Ext == ".tif")
{
                string FilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\DataFiles", FileName);
                using (var fs = new FileStream(FilePath, FileMode.Create))
                {
                    await pic.CopyToAsync(fs);
                    medicine.ImageUrl = FileName;
                }
            }
            else
            {
                TempData["Icon"] = "error";
                TempData["Title"] = "Invalid Image";
                TempData["Message"] = "Image is not a valid image please select jpg,png or any valid formate";

            }
            if (ModelState.IsValid)
            {
                _context.Add(medicine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryFid"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", medicine.CategoryFid);
            ViewData["CompanyFid"] = new SelectList(_context.Companies, "CompanyId", "CompanyName", medicine.CompanyFid);
            return View(medicine);
        }

        // GET: AdmMedicines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return NotFound();
            }
            ViewData["CategoryFid"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            ViewData["CompanyFid"] = new SelectList(_context.Companies, "CompanyId", "CompanyName");
            return View(medicine);
        }

        // POST: AdmMedicines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine,IFormFile pic)
        {
            if (id != medicine.MedicineId)
            {
                return NotFound();
            }
            if (pic != null)
            {
                string FileName = Path.GetFileName(pic.FileName);
                string Ext = Path.GetExtension(pic.FileName).ToLower();
                if (Ext == ".jpg" || Ext == ".png" || Ext == ".bap" || Ext == ".jpeg" || Ext == ".tiff" || Ext == ".tif")
                {
                    string FilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\DataFiles", FileName);
                    using (var fs = new FileStream(FilePath, FileMode.Create))
                    {
                        await pic.CopyToAsync(fs);
                        medicine.ImageUrl = FileName;
                    }
                }
                else
                {
                    TempData["Icon"] = "error";
                    TempData["Title"] = "Invalid Image";
                    TempData["Message"] = "Image is not a valid image please select jpg,png or any valid formate";
                }

               
            }
                try
                {
                    _context.Update(medicine);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicineExists(medicine.MedicineId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));

            ViewData["CategoryFid"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", medicine.CategoryFid);
            ViewData["CompanyFid"] = new SelectList(_context.Companies, "CompanyId", "CompanyName", medicine.CompanyFid);
            return View(medicine);
        }

        // GET: AdmMedicines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicine = await _context.Medicines
                .Include(m => m.CategoryF)
                .Include(m => m.CompanyF)
                .FirstOrDefaultAsync(m => m.MedicineId == id);
            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        // POST: AdmMedicines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine != null)
            {
                _context.Medicines.Remove(medicine);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicineExists(int id)
        {
            return _context.Medicines.Any(e => e.MedicineId == id);
        }
    }
}
