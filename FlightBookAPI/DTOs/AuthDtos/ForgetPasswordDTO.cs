using System.ComponentModel.DataAnnotations;

namespace FlightBookAPI.DTOs.AuthDtos
{
    public class ForgetPasswordDTO
    {
        [Required]
        public string Email { get; set; }
    }
}
