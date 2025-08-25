using FlightBookAPI.DTOs.AirlineDtos;
using FlightBookAPI.DTOs.AirplaneDto;
using FlightBookAPI.DTOs.AirportDtos;
using FlightBookAPI.DTOs.FlightBookingDtos;
using FlightBookAPI.DTOs.TerminalDTOs;
using FlightBookAPI.Models.Flights;
using FlightBookAPI.Models;
using FlightBookAPI.DTOs.AuthDtos;

namespace FlightBookAPI.Mapper
{
    public interface IMappers
    {

        AirlineGetDto ToAirlineDto(Airline airline);
        IEnumerable<AirlineGetDto> ToAirlineDtoList(IEnumerable<Airline> airlines);
        Airline FromAirlineDto(AirlinePostDto dto);

        AirportGetDto ToAirportDto(Airport airport);
        IEnumerable<AirportGetDto> ToAirportDtoList(IEnumerable<Airport> airports);
        Airport FromAirportDto(AirportPostDto dto);

        AirplaneGetDto ToAirplaneDto(Airplane airplane);
        IEnumerable<AirplaneGetDto> ToAirplaneDtoList(IEnumerable<Airplane> airplanes);
        Airplane FromAirplaneDto(AirplanePostDto dto);

        FlightBookingGetDto ToFlightBookingDto(FlightBooking flightBooking);
        IEnumerable<FlightBookingGetDto> ToFlightBookingDtoList(IEnumerable<FlightBooking> flightBookings);
        FlightBooking FromFlightBookingDto(FlightBookingPostDto dto, int flightId);

        TerminalGetDto ToTerminalDto(Terminal terminal);
        IEnumerable<TerminalGetDto> ToTerminalDtoList(IEnumerable<Terminal> terminals);
        Terminal FromTerminalDto(TerminalPostDto dto);
      //  T Map<T>(RoomDTO roomDto);
    }
}
