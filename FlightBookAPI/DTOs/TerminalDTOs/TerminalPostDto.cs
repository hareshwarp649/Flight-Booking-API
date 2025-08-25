using System.ComponentModel.DataAnnotations;

namespace FlightBookAPI.DTOs.TerminalDTOs
{
    public class TerminalPostDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int AirportId { get; set; }
    }
}
