using FlightBookAPI.Infrastructure.IRepository;
using FlightBookAPI.Models;
using FlightBookAPI.Models.enums;
using FlightBookAPI.Models.Flights;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace FlightBookAPI.Services
{
    public class FlightBookingService:IFlightBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<FlightBooking> _flightBookingRepository;

        public FlightBookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _flightBookingRepository = _unitOfWork.FlightBookingRepository;
        }

        public async Task BookFlightAsync(FlightBooking flightBooking, IEnumerable<Seat> seats)
        {
            try
            {
                await _flightBookingRepository.AddAsync(flightBooking);
                await _unitOfWork.CompleteAsync();

                ReserveSeatsOfFlightBooking(flightBooking, seats);
                flightBooking.TotalPrice = CalcFlightBookingTotalPrice(flightBooking);

                await _flightBookingRepository.UpdateAsync(flightBooking);
                await _unitOfWork.CompleteAsync();

            }
            catch
            {
                await _flightBookingRepository.DeleteAsync(flightBooking);
                await _unitOfWork.CompleteAsync();
                throw;
            }
        }

        private double CalcFlightBookingTotalPrice(FlightBooking flightBooking)
        {
            if(flightBooking.Flight is null)
            {
                throw new InvalidOperationException("Cannot calculate total price: missing flight or seat reservations.");
            }
            double price = flightBooking.SeatReservations.Sum(reserve => reserve.Seat?.Class switch
            {
                SeatClass.Economy => flightBooking.Flight.EconomyClassPrice,
                SeatClass.Business => flightBooking.Flight.BusinessClassPrice,
                SeatClass.FirstClass => flightBooking.Flight.FirstClassPrice,
                _=> 0
            });
            return price;
        }

        private void ReserveSeatsOfFlightBooking(FlightBooking flightBooking, IEnumerable<Seat> seats)
        {
            foreach(var seat in seats)
            {
                flightBooking.SeatReservations.Add(new SeatReservation()
                {
                    FlightBookingId = flightBooking.Id,
                    SeatId = seat.Id,
                    Seat = seat,
                });
            }
            return;
        }
    }
}
