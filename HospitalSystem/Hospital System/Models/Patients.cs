using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace HospitalSystem.Models
{
    // موديل المريض - يحتوي على بيانات المريض
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المريض مطلوب")]
        [StringLength(100, MinimumLength = 3)]
        [Display(Name = "اسم المريض")]
        public string Name { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; }

       
      
        public DateTime BirthDate { get; set; }

        [Display(Name = "المرض / الحالة")]
        [StringLength(200)]
        public string? Disease { get; set; }

        [Display(Name = "العنوان")]
        [StringLength(200)]
        public string? Address { get; set; }

        [EmailAddress(ErrorMessage = "بريد إلكتروني غير صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [Display(Name = "الجنس")]
        public Gender Gender { get; set; }


        // Foreign Key - الدكتور المعالج
        [Display(Name = "الدكتور المعالج")]
        public int? DoctorId { get; set; }

        // Navigation Properties
        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }

        public virtual ICollection<Appointment>? Appointments { get; set; }

        // Appointment/Patient registration date must be a concrete type for EF Core mapping.
        // Use DateTime? if the value is optional.
        [Display(Name = "تاريخ التسجيل")]
        [DataType(DataType.DateTime)]
        public DateTime? RegistrationDate { get; set; }
    }

    // Enum للجنس
    public enum Gender
    {
        [Display(Name = "ذكر")]
        Male,
        [Display(Name = "أنثى")]
        Female
    }
}
