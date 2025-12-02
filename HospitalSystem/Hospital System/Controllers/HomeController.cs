using System.Diagnostics;
using Hospital_System.Models;
using Microsoft.AspNetCore.Mvc;
using Hospital_System.Data;
using Microsoft.EntityFrameworkCore;
using HospitalSystem.Models;

namespace Hospital_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HospitalDbContext _context;

        public HomeController(ILogger<HomeController> logger, HospitalDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Doctors
        public async Task<IActionResult> Doctors(string? specialization)
        {
            var query = _context.Doctors
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .AsQueryable();

            var specs = await _context.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .ToListAsync();

            ViewBag.Specializations = specs;

            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(d => d.Specialization == specialization);
            }

            var doctors = await query.ToListAsync();
            return View(doctors);
        }

        // GET: /Home/Clinics
        public async Task<IActionResult> Clinics()
        {
            var clinics = await _context.Clinics.ToListAsync();
            return View(clinics);
        }

        // GET: /Home/DoctorDetails/5
        public async Task<IActionResult> DoctorDetails(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.DoctorClinics)
                    .ThenInclude(dc => dc.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
