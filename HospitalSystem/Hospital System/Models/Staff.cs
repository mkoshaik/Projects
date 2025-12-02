using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    // موديل الموظفين
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الموظف مطلوب")]
        [StringLength(100)]
        [Display(Name = "اسم الموظف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "الرقم القومي مطلوب")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "الرقم القومي يجب أن يكون 14 رقم")]
        [Display(Name = "الرقم القومي")]
        public string NationalId { get; set; }

        [Required(ErrorMessage = "الوظيفة مطلوبة")]
        [StringLength(100)]
        [Display(Name = "الوظيفة")]
        public string Position { get; set; }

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
        public DateTime HireDate { get; set; } = DateTime.Now;

        [Display(Name = "نشط")]
        public bool IsActive { get; set; } = true;
    }

    // Enum لنوع الدوام
    public enum EmploymentType
    {
        [Display(Name = "دوام كامل")]
        FullTime,
        [Display(Name = "دوام جزئي")]
        PartTime
    }
}
