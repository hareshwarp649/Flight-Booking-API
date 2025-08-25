using System.Linq.Expressions;
using FlightBookAPI.DTOs.AuthDtos;
using FlightBookAPI.Models.Room;

namespace FlightBookAPI.Infrastructure.IRepository
{
    public interface IBookingRepository

    {
        Task<BookingDTO> GetByIdAsync(int id);
        Task<IEnumerable<BookingDTO>> GetListAsync(Expression<Func<Booking, bool>>? expression = null);
        Task<bool> AddAsync(BookingDTO bookingDTO);
        Task<bool> UpdateAsync(BookingDTO bookingDTO);
        Task<bool> DeleteAsync(int id);

        Task<bool> SaveAllAsync();
    }
}
