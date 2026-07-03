using System.ComponentModel.DataAnnotations;

namespace Motqin.Dtos.Authentication
{
    public class PhoneLoginRequestDto
    {
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Must be a valid 11-digit Egyptian mobile number.")]
        public string PhoneNumber { get; set; }
    }

    public class PhoneVerifyDto
    {
        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Code { get; set; }
    }

    public class PhoneCompleteSignupDto
    {
        [Required(ErrorMessage = "Phone number is required.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Region is required.")]
        public string Region { get; set; }

        public string? InviterCode { get; set; }
    }
}
