using AutoMapper;
using FlightBookAPI.DTOs.AuthDtos;
using FlightBookAPI.Infrastructure.IRepository;
//using FlightBookAPI.Mapper;
using FlightBookAPI.Models.Room;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlightBookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController(IRoomRepository roomRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetAll()
        {
            var Rooms = await roomRepository.GetListAsync();
            if (Rooms != null && Rooms.Any())
            {
                return Ok(Rooms);
            }
            return NotFound();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDTO>> GetById(int id)
        {
            var room = await roomRepository.GetByIdAsync(id);
            if(room != null)
            {
                return Ok(room);
            }
            return NotFound();
        }

        [HttpGet("filter/{country}")]
        public async Task<ActionResult<RoomDTO>> Filter(string country, int type)
        {
           var rooms=await roomRepository.FilterRooms(country, type);
            if(rooms != null && rooms.Any())
            {
                return Ok(rooms);
            }
            return NotFound();
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int roomId)
        {
            var res=await roomRepository.DeleteRoomAsync(roomId);
            if(res)
            {
                return Ok("deleted");
            }
            return BadRequest();
        }

        [HttpPost("dashboard/room/create")]
        public async Task<ActionResult> Create(RoomDTO roomDto)
        {
            if(roomDto == null)
                return NotFound("Not Found Room");

            var room= await roomRepository.AddRoomDashboardAsync(roomDto);
            if(await roomRepository.SaveAllAsync())
                return Ok(room.RoomId);
            return NotFound();
        }

        [HttpPut("dashboard/room/{id}")]
        public async Task<ActionResult> UpdateRoom(int id, [FromBody] RoomDTO roomDto)
        {
            var room = await roomRepository.GetByIdAsync(id);
            if (room == null) return NotFound("the room is not found");
            //var roomUpdate = mapper.Map<Room>(roomDto);
            var roomUpdate=mapper.Map<Room>(roomDto);
            roomRepository.UpdateRoom(roomUpdate);
            if (await roomRepository.SaveAllAsync()) return NoContent();
            return NotFound();
        }

        [HttpDelete("Dashboard/delete/{id}")]
        public async Task<ActionResult> DeleteRoom(int id)
        {
            var room = await roomRepository.GetRoomWithIdAsync(id);
            if (room is null)
                return NotFound();

            roomRepository.DeleteRoom(room);
            if (await roomRepository.SaveAllAsync())
                return Ok();
            return NotFound();
        }
    }
}
