using System.ComponentModel.DataAnnotations;

namespace Motqin.Dtos.Authentication
{
    public class RegionDto
    {
        [Required(ErrorMessage = "Region is required.")]
        public string Region { get; set; } 
    }
}
