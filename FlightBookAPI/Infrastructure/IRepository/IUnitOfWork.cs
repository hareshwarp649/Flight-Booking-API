using FlightBookAPI.Models.Flights;
using FlightBookAPI.Models;

namespace FlightBookAPI.Infrastructure.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Airline> AirlineRepository { get; }
        IGenericRepository<Airport> AirportRepository { get; }
        IGenericRepository<Airplane> AirplaneRepository { get; }
        IGenericRepository<Feature> FeatureRepository { get; }
        IGenericRepository<Location> LocationRepository { get; }
        IGenericRepository<Flight> FlightRepository { get; }
        IGenericRepository<Seat> SeatRepository { get; }
        IGenericRepository<FlightBooking> FlightBookingRepository { get; }
        IGenericRepository<Terminal> TerminalRepository { get; }
        IGenericRepository<Category> CategoryRepository { get; }


        Task<int> CompleteAsync();
    }
}
