using Hospital_System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Areas.Admin.Controllers
{
    // كنترولر لوحة التحكم الرئيسية
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly HospitalDbContext _context;

        public DashboardController(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // إحصائيات عامة
            ViewBag.DoctorsCount = await _context.Doctors.CountAsync();
            ViewBag.PatientsCount = await _context.Patients.CountAsync();
            ViewBag.ClinicsCount = await _context.Clinics.CountAsync(c => c.IsActive);
            ViewBag.StaffCount = await _context.Staff.CountAsync(s => s.IsActive);

            // مواعيد اليوم
            ViewBag.TodayAppointments = await _context.Appointments
                .CountAsync(a => ((DateTime)a.AppointmentDate).Date == DateTime.Today);

            // مواعيد قيد الانتظار
            ViewBag.PendingAppointments = await _context.Appointments
                .CountAsync(a => a.Status == Models.AppointmentStatus.Pending);

            // آخر المواعيد
            ViewBag.RecentAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();

            // آخر المرضى المسجلين
            ViewBag.RecentPatients = await _context.Patients
                .OrderByDescending(p => p.RegistrationDate)
                .Take(5)
                .ToListAsync();

            // إحصائيات الأطباء حسب التخصص
            ViewBag.DoctorsBySpecialization = await _context.Doctors
                .GroupBy(d => d.Specialization)
                .Select(g => new { Specialization = g.Key, Count = g.Count() })
                .ToListAsync();

            // إجمالي الإيرادات المتوقعة (من المواعيد المكتملة)
            ViewBag.TotalRevenue = await _context.Appointments
                .Where(a => a.Status == Models.AppointmentStatus.Completed)
                .Include(a => a.Doctor)
                .SumAsync(a => a.Doctor!.ConsultationFee);

            return View();
        }

        // تقرير المرضى لكل طبيب
        public async Task<IActionResult> PatientsReport()
        {
            var report = await _context.Doctors
                .Include(d => d.Patients)
                .Select(d => new
                {
                    DoctorName = d.Name,
                    Specialization = d.Specialization,
                    PatientsCount = d.Patients!.Count,
                    AppointmentsCount = d.Appointments!.Count
                })
                .OrderByDescending(r => r.PatientsCount)
                .ToListAsync();

            return View(report);
        }

        // تقرير المواعيد
        public async Task<IActionResult> AppointmentsReport(DateTime? fromDate, DateTime? toDate)
        {
            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.Clinic)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                appointments = appointments.Where(a => ((DateTime)a.AppointmentDate) >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                appointments = appointments.Where(a => ((DateTime)a.AppointmentDate) <= toDate.Value);
            }

            var report = await appointments
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.Report = report;

            return View(await appointments.ToListAsync());
        }
    }
}