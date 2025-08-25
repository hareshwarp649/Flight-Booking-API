using System.Linq.Expressions;
using FlightBookAPI.DTOs.AuthDtos;
using FlightBookAPI.Models.Room;

namespace FlightBookAPI.Infrastructure.IRepository
{
    public interface IRoomDetailsRepository
    {
      Task<int> AddRoomBookingDetailsAsync(DetailsDTO detailsDTO);
      Task<DetailsDTO> GetByIdAsync(int id);
        Task<IEnumerable<DetailsDTO>> GetListAsync(Expression<Func<RoomBookingDetails, bool>>? expression = null);  
        Task<bool> UpdateAsync(DetailsDTO detailsDTO);
        Task<bool> DeleteAsync(int id);
        Task<bool> SaveAllAsync();
    }
}
