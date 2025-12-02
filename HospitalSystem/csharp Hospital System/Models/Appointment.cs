using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public enum AppointmentStatus { Pending, Confirmed, Cancelled, Completed }

public class Appointment
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "حالة الموعد")]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    [Display(Name = "ملاحظات")]
    [StringLength(500)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "المريض مطلوب")]
    [Display(Name = "المريض")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "الدكتور مطلوب")]
    [Display(Name = "الدكتور")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "العيادة مطلوبة")]
    [Display(Name = "العيادة")]
    public int ClinicId { get; set; }

    [ForeignKey("PatientId")]
    public virtual Patient? Patient { get; set; }

    [ForeignKey("DoctorId")]
    public virtual Doctor? Doctor { get; set; }

    [ForeignKey("ClinicId")]
    public virtual Clinic? Clinic { get; set; }

    [Display(Name = "تاريخ الموعد")]
    [DataType(DataType.DateTime)]
    public DateTime? AppointmentDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}