using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    // موديل الدكتور - يحتوي على بيانات الطبيب الأساسية
    public class Doctor
    {
        [Key] // المفتاح الأساسي
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الدكتور مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 و 100 حرف")]
        [Display(Name = "اسم الدكتور")]
        public string Name { get; set; }

        [Required(ErrorMessage = "التخصص مطلوب")]
        [StringLength(50)]
        [Display(Name = "التخصص")]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم هاتف غير صحيح")]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; }

        [Display(Name = "رسوم الكشف")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 10000, ErrorMessage = "الرسوم يجب أن تكون بين 0 و 10000")]
        public decimal ConsultationFee { get; set; }

        [Display(Name = "صورة الدكتور")]
        public string? ImageUrl { get; set; }

        [Display(Name = "نبذة عن الدكتور")]
        [StringLength(500)]
        public string? Bio { get; set; }

        // Navigation Properties - علاقات الجداول
        // علاقة One-to-Many مع المرضى
        public virtual ICollection<Patient>? Patients { get; set; }

        // علاقة One-to-Many مع المواعيد
        public virtual ICollection<Appointment>? Appointments { get; set; }

        // علاقة Many-to-Many مع العيادات
        public virtual ICollection<DoctorClinic>? DoctorClinics { get; set; }
    }
}