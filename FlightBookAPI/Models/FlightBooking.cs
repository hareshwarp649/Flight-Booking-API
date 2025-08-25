using System.ComponentModel.DataAnnotations;
using FlightBookAPI.Models.enums;
using System.ComponentModel.DataAnnotations.Schema;
using FlightBookAPI.Models.Flights;
using FlightBookAPI.Data;

namespace FlightBookAPI.Models
{
    public class FlightBooking
    {
        [Key]
        public int Id { get; set; }
        public string? UserId { get; set; } 

        public virtual ApplicationUser? User  { get; set; }

        public double? TotalPrice { get; set; } 

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        public FlightBookingStatus Status { get; set; } = FlightBookingStatus.Pending;

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        public int FlightId { get; set; }

        [ForeignKey("FlightId")]
        public virtual Flight Flight { get; set; }

        public virtual ICollection<SeatReservation> SeatReservations { get; set; } = new List<SeatReservation>();
    }
}
