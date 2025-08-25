using FlightBookAPI.Data;
using FlightBookAPI.DTOs.AuthDtos;
using FlightBookAPI.Infrastructure.IRepository;
using FlightBookAPI.Models.Room;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FlightBookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController(IBookingRepository bookingRepository, UserManager<ApplicationUser> userManager) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetAll()
        {
            var bookings = await bookingRepository.GetListAsync();
            if (bookings != null && bookings.Any())
            {
                return Ok(bookings);
            }
            return NotFound();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDTO>> GetById(int id)
        {
            var bookings = await bookingRepository.GetByIdAsync(id);
            if (bookings != null) return Ok(bookings);
            return NotFound();

        }


        [HttpPost]
        public async Task<ActionResult<BookingDTO>> AddBooking(BookingDTO bookingDTO)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity is { } && User.Identity.IsAuthenticated)
                {
                    string userId = User
                        .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (userId == null) return BadRequest();

                    bookingDTO.UserId = userId;
                    var result = await bookingRepository.AddAsync(bookingDTO);
                    if (result) return Ok();
                }
            }
            return BadRequest();
        }

        [HttpPut]
        public async Task<ActionResult<Booking>> Update(BookingDTO bookingDTO)
        {
            if (ModelState.IsValid)
            {
                var result = await bookingRepository.UpdateAsync(bookingDTO);
                if (result) { return Ok(bookingDTO); }
                else return BadRequest("cant update");
            }
            return BadRequest();
        }


        [HttpDelete]
        public async Task<ActionResult> Delete(int bookingId)
        {
            var res = await bookingRepository.DeleteAsync(bookingId);
            if (res) { return Ok("deleted"); }
            return BadRequest();
        }
    }
}
