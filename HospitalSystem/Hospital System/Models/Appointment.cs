using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    // موديل المواعيد
    public class Appointment
    {
        [Key]
        public int Id { get; set; }


        

        [Display(Name = "حالة الموعد")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        [Display(Name = "ملاحظات")]
        [StringLength(500)]
        public string? Notes { get; set; }

     

        // Foreign Keys
        [Required(ErrorMessage = "المريض مطلوب")]
        [Display(Name = "المريض")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "الدكتور مطلوب")]
        [Display(Name = "الدكتور")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "العيادة مطلوبة")]
        [Display(Name = "العيادة")]
        public int ClinicId { get; set; }

        // Navigation Properties
        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }

        [ForeignKey("ClinicId")]
        public virtual Clinic? Clinic { get; set; }

        // Use a concrete date/time type (nullable if optional). EF Core cannot map 'object'.
        [Display(Name = "تاريخ الموعد")]
        [DataType(DataType.DateTime)]
        public DateTime? AppointmentDate { get; set; }

        public DateTime CreatedAt { get; internal set; }
    }

    // Enum لحالة الموعد
    public enum AppointmentStatus
    {
        [Display(Name = "قيد الانتظار")]
        Pending,
        [Display(Name = "مؤكد")]
        Confirmed,
        [Display(Name = "مكتمل")]
        Completed,
        [Display(Name = "ملغي")]
        Cancelled
    }
}