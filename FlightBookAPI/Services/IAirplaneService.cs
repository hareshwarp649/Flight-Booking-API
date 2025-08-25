using FlightBookAPI.Models.Flights;

namespace FlightBookAPI.Services
{
    public interface IAirplaneService
    {
        Task UpdateAirplaneFeaturesAsync(Airplane airplane, IEnumerable<string> features);
        Task CreateAirplaneSeatsAsync(Airplane airplane, int economySeats, int businessSeats, int firstClassSeats);
    }
}
