using Hospital_System.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    // كنترولر المواعيد
    public class AppointmentsController : Controller
    {
        private readonly HospitalDbContext _context;

        public AppointmentsController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Appointments
        public async Task<IActionResult> Index(DateTime? date, int? doctorId, AppointmentStatus? status)
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Clinic)
                .AsQueryable();

            // فلترة بالتاريخ
            if (date.HasValue)
            {
                appointments = appointments.Where(a => ((DateTime)a.AppointmentDate).Date == date.Value.Date);
            }

            // فلترة بالدكتور
            if (doctorId.HasValue)
            {
                appointments = appointments.Where(a => a.DoctorId == doctorId);
            }

            // فلترة بالحالة
            if (status.HasValue)
            {
                appointments = appointments.Where(a => a.Status == status);
            }

            // ترتيب بالتاريخ
            appointments = appointments.OrderByDescending(a => a.AppointmentDate);

            ViewBag.Doctors = new SelectList(_context.Doctors, "Id", "Name");
            return View(await appointments.ToListAsync());
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Clinic)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        // GET: Appointments/Create
        public IActionResult Create(int? patientId)
        {
            ViewBag.Patients = new SelectList(_context.Patients, "Id", "Name", patientId);
            ViewBag.Doctors = new SelectList(_context.Doctors, "Id", "Name");
            ViewBag.Clinics = new SelectList(_context.Clinics.Where(c => c.IsActive), "Id", "Name");
            return View();
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                // التحقق من عدم وجود تعارض في المواعيد
                var conflict = await _context.Appointments.AnyAsync(a =>
                    a.DoctorId == appointment.DoctorId &&

                    a.Status != AppointmentStatus.Cancelled);

                if (conflict)
                {
                    ModelState.AddModelError("AppointmentDate", "هذا الموعد محجوز مسبقاً لدى هذا الدكتور");
                }
                else
                {
                    appointment.CreatedAt = DateTime.Now;
                    _context.Add(appointment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم حجز الموعد بنجاح";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Patients = new SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
            ViewBag.Doctors = new SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
            ViewBag.Clinics = new SelectList(_context.Clinics.Where(c => c.IsActive), "Id", "Name", appointment.ClinicId);
            return View(appointment);
        }

        // GET: Appointments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            ViewBag.Patients = new SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
            ViewBag.Doctors = new SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
            ViewBag.Clinics = new SelectList(_context.Clinics.Where(c => c.IsActive), "Id", "Name", appointment.ClinicId);
            return View(appointment);
        }

        // POST: Appointments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تحديث الموعد بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = new SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
            ViewBag.Doctors = new SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
            ViewBag.Clinics = new SelectList(_context.Clinics.Where(c => c.IsActive), "Id", "Name", appointment.ClinicId);
            return View(appointment);
        }

        // تغيير حالة الموعد
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            appointment.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Appointments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (appointment == null) return NotFound();
            return View(appointment);
        }

        // POST: Appointments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الموعد بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AppointmentExists(int id) => _context.Appointments.Any(e => e.Id == id);
    }
}