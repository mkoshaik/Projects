using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    // جدول وسيط للعلاقة Many-to-Many بين Doctor و Clinic
    public class DoctorClinic
    {
        [Key]
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public int ClinicId { get; set; }

        [Display(Name = "أيام العمل")]
        public string? WorkDays { get; set; }

        [Display(Name = "ساعات العمل")]
        public string? WorkHours { get; set; }

        // Navigation Properties
        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }

        [ForeignKey("ClinicId")]
        public virtual Clinic? Clinic { get; set; }
    }
}