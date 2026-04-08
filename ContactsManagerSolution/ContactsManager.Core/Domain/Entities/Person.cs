using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Entities
{
    /// <summary>
    /// Person Domain model class
    /// </summary>
    public class Person
    {
        [Key]
        public Guid? PersonID { get; set; }

        //nvarchar(max) not prefered 
        [StringLength(40)] //nvarchar(40)
        public string? PersonName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        [StringLength(40)] //nvarchar(40)


        public string? Email { get; set; }

        //bit datatype
        public bool? ReceivedNewsLetter { get; set; }

        [StringLength(200)] //nvarchar(40)

        public string? Address { get; set; } //nvarchar(200)
        public Guid? CountryID { get; set; } //uniqueidentifier

        public string? TIN { get; set; }

        [ForeignKey("CountryID")]
        public Country? Country { get; set; }

        public override string ToString()
        {
            return $"PersonID: {PersonID}, PersonName: {PersonName}," +
                $" DateOfBirth: {DateOfBirth}, Country: {Country?.CountryName}, Address: {Address}," +
                $"Email: {Email}";

        }
    }
}
