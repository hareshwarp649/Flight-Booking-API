using FlightBookAPI.Models;
using FlightBookAPI.Models.Flights;

namespace FlightBookAPI.Services
{
    public interface IFlightBookingService
    {
        Task BookFlightAsync(FlightBooking flightBooking, IEnumerable<Seat> seats);
    }
}
