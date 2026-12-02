using System.ComponentModel.DataAnnotations;

namespace TourWebAPI.Models
{

    public class Place
    {

        public int Id { get; set; }


        [Required]
        [MaxLength(25)]
        public string Name { get; set; } = string.Empty;


        [Required]
        [MaxLength(200)]
        public string Desc { get; set; } = string.Empty;


        public int? Altitude { get; set; }


        [MaxLength(25)]
        public string? Type { get; set; } = string.Empty;

    }
}