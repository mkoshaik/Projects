using Hospital_System.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    // كنترولر الأطباء - يدير عمليات CRUD للدكاترة
    public class DoctorsController : Controller
    {
        private readonly HospitalDbContext _context;

        // Dependency Injection للـ DbContext
        public DoctorsController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Doctors - عرض قائمة الدكاترة
        public async Task<IActionResult> Index()
        {
            var doctors = await _context.Doctors
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .ToListAsync();
            return View(doctors);
        }

        // GET: Doctors/Details/5 - عرض تفاصيل دكتور
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctors
                .Include(d => d.Patients)
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            return View(doctor);
        }

        // GET: Doctors/Create - صفحة إنشاء دكتور جديد
        public IActionResult Create()
        {
            ViewBag.Clinics = _context.Clinics.Where(c => c.IsActive).ToList();
            return View();
        }

        // POST: Doctors/Create - حفظ الدكتور الجديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor, int[] selectedClinics)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctor);
                await _context.SaveChangesAsync();

                // إضافة العيادات المختارة
                if (selectedClinics != null)
                {
                    foreach (var clinicId in selectedClinics)
                    {
                        _context.DoctorClinics.Add(new DoctorClinic
                        {
                            DoctorId = doctor.Id,
                            ClinicId = clinicId
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "تم إضافة الدكتور بنجاح";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clinics = _context.Clinics.Where(c => c.IsActive).ToList();
            return View(doctor);
        }

        // GET: Doctors/Edit/5 - صفحة تعديل الدكتور
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctors
                .Include(d => d.DoctorClinics)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            ViewBag.Clinics = _context.Clinics.Where(c => c.IsActive).ToList();
            ViewBag.SelectedClinics = doctor.DoctorClinics?.Select(dc => dc.ClinicId).ToList();
            return View(doctor);
        }

        // POST: Doctors/Edit/5 - حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor, int[] selectedClinics)
        {
            if (id != doctor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doctor);

                    // حذف العيادات القديمة
                    var oldClinics = _context.DoctorClinics.Where(dc => dc.DoctorId == id);
                    _context.DoctorClinics.RemoveRange(oldClinics);

                    // إضافة العيادات الجديدة
                    if (selectedClinics != null)
                    {
                        foreach (var clinicId in selectedClinics)
                        {
                            _context.DoctorClinics.Add(new DoctorClinic
                            {
                                DoctorId = doctor.Id,
                                ClinicId = clinicId
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تحديث بيانات الدكتور بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctor.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clinics = _context.Clinics.Where(c => c.IsActive).ToList();
            return View(doctor);
        }

        // GET: Doctors/Delete/5 - صفحة تأكيد الحذف
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctors
                .Include(d => d.Patients)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            return View(doctor);
        }

        // POST: Doctors/Delete/5 - تنفيذ الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الدكتور بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id) => _context.Doctors.Any(e => e.Id == id);
    }
}