using AutoMapper;
using FlightBookAPI.DTOs.AuthDtos;
using FlightBookAPI.Models.Room;

namespace FlightBookAPI.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Room, RoomDTO>().ReverseMap();
            CreateMap<Images, RoomImagesDTO>().ReverseMap();
            CreateMap<RoomBookingDetails, DetailsDTO>().ReverseMap();
            CreateMap<Booking, BookingDTO>().ReverseMap();
        }
    }
}
