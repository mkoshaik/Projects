using Microsoft.EntityFrameworkCore;
using HospitalSystem.Models;

namespace Hospital_System.Data
{
    // كلاس الـ DbContext - يمثل الاتصال بقاعدة البيانات
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {
        }

        // DbSets - تمثل الجداول في قاعدة البيانات
        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Clinic> Clinics { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<Staff> Staff { get; set; } = null!;
        public DbSet<DoctorClinic> DoctorClinics { get; set; } = null!;

        // تكوين العلاقات والقيود
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ====== تكوين جدول Doctor ======
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Specialization).IsRequired().HasMaxLength(50);

                // فهرس على التخصص للبحث السريع
                entity.HasIndex(d => d.Specialization);
            });

            // ====== تكوين جدول Patient ======
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);

                // علاقة One-to-Many مع Doctor
                entity.HasOne(p => p.Doctor)
                      .WithMany(d => d.Patients)
                      .HasForeignKey(p => p.DoctorId)
                      .OnDelete(DeleteBehavior.SetNull); // عند حذف الدكتور، يصبح DoctorId = null
            });

            // ====== تكوين جدول Clinic ======
            modelBuilder.Entity<Clinic>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            });

            // ====== تكوين جدول Appointment ======
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(a => a.Id);

                // علاقة مع Patient
                entity.HasOne(a => a.Patient)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.PatientId)
                      .OnDelete(DeleteBehavior.Cascade); // حذف المواعيد عند حذف المريض

                // علاقة مع Doctor
                entity.HasOne(a => a.Doctor)
                      .WithMany(d => d.Appointments)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict); // منع حذف الدكتور إذا له مواعيد

                // علاقة مع Clinic
                entity.HasOne(a => a.Clinic)
                      .WithMany(c => c.Appointments)
                      .HasForeignKey(a => a.ClinicId)
                      .OnDelete(DeleteBehavior.Restrict); // منع حذف العيادة إذا لها مواعيد
            });

            // ====== تكوين جدول Staff ======
            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.NationalId).IsRequired().HasMaxLength(14);

                // الرقم القومي يجب أن يكون فريد
                entity.HasIndex(s => s.NationalId).IsUnique();
            });

            // ====== تكوين جدول DoctorClinic (Many-to-Many) ======
            modelBuilder.Entity<DoctorClinic>(entity =>
            {
                entity.HasKey(dc => dc.Id);

                // فهرس مركب فريد لمنع التكرار
                entity.HasIndex(dc => new { dc.DoctorId, dc.ClinicId }).IsUnique();

                // علاقة مع Doctor
                entity.HasOne(dc => dc.Doctor)
                      .WithMany(d => d.DoctorClinics)
                      .HasForeignKey(dc => dc.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);

                // علاقة مع Clinic
                entity.HasOne(dc => dc.Clinic)
                      .WithMany(c => c.DoctorClinics)
                      .HasForeignKey(dc => dc.ClinicId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ====== إضافة بيانات أولية (Seed Data) ======
            SeedData(modelBuilder);
        }

        // دالة لإضافة بيانات تجريبية
        private void SeedData(ModelBuilder modelBuilder)
        {
            // بيانات العيادات
            modelBuilder.Entity<Clinic>().HasData(
                new Clinic { Id = 1, Name = "عيادة الباطنة", Location = "الدور الأول", RoomNumber = "101" },
                new Clinic { Id = 2, Name = "عيادة العظام", Location = "الدور الثاني", RoomNumber = "201" },
                new Clinic { Id = 3, Name = "عيادة الأطفال", Location = "الدور الأول", RoomNumber = "102" },
                new Clinic { Id = 4, Name = "عيادة القلب", Location = "الدور الثالث", RoomNumber = "301" },
                new Clinic { Id = 5, Name = "عيادة الجلدية", Location = "الدور الثاني", RoomNumber = "202" }
            );

            // بيانات الدكاترة
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "د. أحمد محمد", Specialization = "باطنة", Phone = "01012345678", ConsultationFee = 200 },
                new Doctor { Id = 2, Name = "د. سارة علي", Specialization = "أطفال", Phone = "01112345678", ConsultationFee = 250 },
                new Doctor { Id = 3, Name = "د. محمود حسن", Specialization = "عظام", Phone = "01212345678", ConsultationFee = 300 },
                new Doctor { Id = 4, Name = "د. فاطمة أحمد", Specialization = "قلب", Phone = "01512345678", ConsultationFee = 350 },
                new Doctor { Id = 5, Name = "د. خالد إبراهيم", Specialization = "جلدية", Phone = "01012345679", ConsultationFee = 200 }
            );

            // ربط الدكاترة بالعيادات
            modelBuilder.Entity<DoctorClinic>().HasData(
                new DoctorClinic { Id = 1, DoctorId = 1, ClinicId = 1, WorkDays = "السبت - الأربعاء", WorkHours = "9:00 - 14:00" },
                new DoctorClinic { Id = 2, DoctorId = 2, ClinicId = 3, WorkDays = "الأحد - الخميس", WorkHours = "10:00 - 15:00" },
                new DoctorClinic { Id = 3, DoctorId = 3, ClinicId = 2, WorkDays = "السبت - الأربعاء", WorkHours = "14:00 - 20:00" },
                new DoctorClinic { Id = 4, DoctorId = 4, ClinicId = 4, WorkDays = "الأحد - الخميس", WorkHours = "9:00 - 13:00" },
                new DoctorClinic { Id = 5, DoctorId = 5, ClinicId = 5, WorkDays = "السبت - الأربعاء", WorkHours = "16:00 - 21:00" }
            );

            // بيانات الموظفين
            modelBuilder.Entity<Staff>().HasData(
                new Staff { Id = 1, Name = "محمد عبدالله", NationalId = "29901011234567", Position = "موظف استقبال", Salary = 5000, EmploymentType = EmploymentType.FullTime },
                new Staff { Id = 2, Name = "نورا حسين", NationalId = "29502021234567", Position = "ممرضة", Salary = 6000, EmploymentType = EmploymentType.FullTime },
                new Staff { Id = 3, Name = "أحمد سعيد", NationalId = "29803031234567", Position = "فني مختبر", Salary = 4500, EmploymentType = EmploymentType.PartTime }
            );
        }
    }
}