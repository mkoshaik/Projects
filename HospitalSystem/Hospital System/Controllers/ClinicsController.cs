using Hospital_System.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    // كنترولر العيادات
    public class ClinicsController : Controller
    {
        private readonly HospitalDbContext _context;

        public ClinicsController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Clinics
        public async Task<IActionResult> Index()
        {
            var clinics = await _context.Clinics
                .Include(c => c.DoctorClinics)
                    .ThenInclude(dc => dc.Doctor)
                .ToListAsync();
            return View(clinics);
        }

        // GET: Clinics/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var clinic = await _context.Clinics
                .Include(c => c.DoctorClinics)
                    .ThenInclude(dc => dc.Doctor)
                .Include(c => c.Appointments)
                    .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null) return NotFound();

            return View(clinic);
        }

        // GET: Clinics/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clinics/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Clinic clinic)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clinic);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة العيادة بنجاح";
                return RedirectToAction(nameof(Index));
            }
            return View(clinic);
        }

        // GET: Clinics/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic == null) return NotFound();
            return View(clinic);
        }

        // POST: Clinics/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Clinic clinic)
        {
            if (id != clinic.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clinic);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تحديث بيانات العيادة بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClinicExists(clinic.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(clinic);
        }

        // GET: Clinics/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var clinic = await _context.Clinics.FirstOrDefaultAsync(c => c.Id == id);
            if (clinic == null) return NotFound();
            return View(clinic);
        }

        // POST: Clinics/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic != null)
            {
                _context.Clinics.Remove(clinic);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف العيادة بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClinicExists(int id) => _context.Clinics.Any(e => e.Id == id);
    }
}
