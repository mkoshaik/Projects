using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Clinic
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم العيادة مطلوب")]
    [StringLength(100)]
    [Display(Name = "اسم العيادة")]
    public string Name { get; set; } = null!;

    [Display(Name = "الموقع / الدور")]
    [StringLength(100)]
    public string? Location { get; set; }

    [Display(Name = "الوصف")]
    [StringLength(300)]
    public string? Description { get; set; }

    [Display(Name = "رقم الغرفة")]
    public string? RoomNumber { get; set; }

    [Display(Name = "نشطة")]
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Appointment>? Appointments { get; set; }
    public virtual ICollection<DoctorClinic>? DoctorClinics { get; set; }
}using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Clinic
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم العيادة مطلوب")]
    [StringLength(100)]
    [Display(Name = "اسم العيادة")]
    public string Name { get; set; } = null!;

    [Display(Name = "الموقع / الدور")]
    [StringLength(100)]
    public string? Location { get; set; }

    [Display(Name = "الوصف")]
    [StringLength(300)]
    public string? Description { get; set; }

    [Display(Name = "رقم الغرفة")]
    public string? RoomNumber { get; set; }

    [Display(Name = "نشطة")]
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Appointment>? Appointments { get; set; }
    public virtual ICollection<DoctorClinic>? DoctorClinics { get; set; }
}