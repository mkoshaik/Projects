using Hospital_System.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    // كنترولر الموظفين
    public class StaffController : Controller
    {
        private readonly HospitalDbContext _context;

        public StaffController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Staff
        public async Task<IActionResult> Index(EmploymentType? employmentType)
        {
            var staff = _context.Staff.AsQueryable();

            // فلترة بنوع الدوام
            if (employmentType.HasValue)
            {
                staff = staff.Where(s => s.EmploymentType == employmentType);
            }

            ViewBag.EmploymentType = employmentType;
            return View(await staff.ToListAsync());
        }

        // GET: Staff/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Id == id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        // GET: Staff/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Staff staff)
        {
            // التحقق من عدم تكرار الرقم القومي
            if (_context.Staff.Any(s => s.NationalId == staff.NationalId))
            {
                ModelState.AddModelError("NationalId", "الرقم القومي مسجل مسبقاً");
            }

            if (ModelState.IsValid)
            {
                _context.Add(staff);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الموظف بنجاح";
                return RedirectToAction(nameof(Index));
            }
            return View(staff);
        }

        // GET: Staff/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        // POST: Staff/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Staff staff)
        {
            if (id != staff.Id) return NotFound();

            // التحقق من عدم تكرار الرقم القومي (باستثناء الموظف الحالي)
            if (_context.Staff.Any(s => s.NationalId == staff.NationalId && s.Id != id))
            {
                ModelState.AddModelError("NationalId", "الرقم القومي مسجل مسبقاً");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(staff);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تحديث بيانات الموظف بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StaffExists(staff.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(staff);
        }

        // GET: Staff/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Id == id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        // POST: Staff/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff != null)
            {
                _context.Staff.Remove(staff);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الموظف بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool StaffExists(int id) => _context.Staff.Any(e => e.Id == id);
    }
}