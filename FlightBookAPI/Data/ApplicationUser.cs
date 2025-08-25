using FlightBookAPI.Models.Room;
using FlightBookAPI.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FlightBookAPI.Data
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<FlightBooking> FlightBookings { get; set; } = new List<FlightBooking>();
    }
}
