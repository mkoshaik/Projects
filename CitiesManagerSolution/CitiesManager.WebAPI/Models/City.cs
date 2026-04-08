using System.ComponentModel.DataAnnotations;

namespace CitiesManager.WebAPI.Models
{
    public class City
    {
        [Key]
        public Guid CiytId { get; set; }
        public string? CityName { get; set; }   
    }
}
