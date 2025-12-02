using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public enum EmploymentType { FullTime, PartTime }

public class Staff
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم الموظف مطلوب")]
    [StringLength(100)]
    [Display(Name = "اسم الموظف")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "الرقم القومي مطلوب")]
    [StringLength(14, MinimumLength = 14, ErrorMessage = "الرقم القومي يجب أن يكون 14 رقم")]
    [Display(Name = "الرقم القومي")]
    public string NationalId { get; set; } = null!;

    [Required(ErrorMessage = "الوظيفة مطلوبة")]
    [StringLength(100)]
    [Display(Name = "الوظيفة")]
    public string Position { get; set; } = null!;

    [Required(ErrorMessage = "المرتب مطلوب")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 1000000)]
    [Display(Name = "المرتب")]
    public decimal Salary { get; set; }

    [Required]
    [Display(Name = "نوع الدوام")]
    public EmploymentType EmploymentType { get; set; }

    [Display(Name = "رقم الهاتف")]
    [Phone]
    public string? Phone { get; set; }

    [Display(Name = "تاريخ التعيين")]
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "نشط")]
    public bool IsActive { get; set; } = true;
}