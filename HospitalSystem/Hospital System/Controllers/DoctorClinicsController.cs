using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalSystem.Models;
using Hospital_System.Data;

namespace Hospital_System.Controllers
{
    public class DoctorClinicsController : Controller
    {
        private readonly HospitalDbContext _context;

        public DoctorClinicsController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: DoctorClinics
        public async Task<IActionResult> Index()
        {
            var hospitalDbContext = _context.DoctorClinics.Include(d => d.Clinic).Include(d => d.Doctor);
            return View(await hospitalDbContext.ToListAsync());
        }

        // GET: DoctorClinics/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctorClinic = await _context.DoctorClinics
                .Include(d => d.Clinic)
                .Include(d => d.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctorClinic == null)
            {
                return NotFound();
            }

            return View(doctorClinic);
        }

        // GET: DoctorClinics/Create
        public IActionResult Create()
        {
            ViewData["ClinicId"] = new SelectList(_context.Clinics, "Id", "Name");
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name");
            return View();
        }

        // POST: DoctorClinics/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DoctorId,ClinicId,WorkDays,WorkHours")] DoctorClinic doctorClinic)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctorClinic);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClinicId"] = new SelectList(_context.Clinics, "Id", "Name", doctorClinic.ClinicId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name", doctorClinic.DoctorId);
            return View(doctorClinic);
        }

        // GET: DoctorClinics/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctorClinic = await _context.DoctorClinics.FindAsync(id);
            if (doctorClinic == null)
            {
                return NotFound();
            }
            ViewData["ClinicId"] = new SelectList(_context.Clinics, "Id", "Name", doctorClinic.ClinicId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name", doctorClinic.DoctorId);
            return View(doctorClinic);
        }

        // POST: DoctorClinics/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DoctorId,ClinicId,WorkDays,WorkHours")] DoctorClinic doctorClinic)
        {
            if (id != doctorClinic.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doctorClinic);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorClinicExists(doctorClinic.Id))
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
            ViewData["ClinicId"] = new SelectList(_context.Clinics, "Id", "Name", doctorClinic.ClinicId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name", doctorClinic.DoctorId);
            return View(doctorClinic);
        }

        // GET: DoctorClinics/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctorClinic = await _context.DoctorClinics
                .Include(d => d.Clinic)
                .Include(d => d.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctorClinic == null)
            {
                return NotFound();
            }

            return View(doctorClinic);
        }

        // POST: DoctorClinics/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctorClinic = await _context.DoctorClinics.FindAsync(id);
            if (doctorClinic != null)
            {
                _context.DoctorClinics.Remove(doctorClinic);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoctorClinicExists(int id)
        {
            return _context.DoctorClinics.Any(e => e.Id == id);
        }
    }
}
