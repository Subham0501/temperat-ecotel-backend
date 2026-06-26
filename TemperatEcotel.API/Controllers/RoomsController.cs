using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _roomService.GetAllRoomsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _roomService.GetRoomByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Room not found." });
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] RoomSearchRequest request)
        {
            var result = await _roomService.SearchRoomsAsync(request);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            var result = await _roomService.CreateRoomAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateRoomDto dto)
        {
            try
            {
                var result = await _roomService.UpdateRoomAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Room not found." });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _roomService.DeleteRoomAsync(id);
            if (!success) return NotFound(new { Message = "Room not found." });
            return NoContent();
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleStatus(Guid id, [FromBody] RoomStatusUpdateDto dto)
        {
            var success = await _roomService.ToggleRoomStatusAsync(id, dto.Status);
            if (!success) return BadRequest(new { Message = "Status update failed. Verify room ID and status value." });
            return Ok(new { Message = $"Room status updated to {dto.Status}." });
        }

        [HttpPost("{id}/images")]
        [Authorize(Roles = "Admin")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UploadImages(Guid id, [FromForm] List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { Message = "Select at least one image to upload." });
            }

            var uploads = new List<(Stream Stream, string FileName)>();
            foreach (var file in files.Where(f => f.Length > 0))
            {
                uploads.Add((file.OpenReadStream(), file.FileName));
            }

            try
            {
                var result = await _roomService.AddRoomImagesAsync(id, uploads);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Room not found." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{roomId}/images/{imageId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteImage(Guid roomId, Guid imageId)
        {
            var success = await _roomService.RemoveRoomImageAsync(roomId, imageId);
            if (!success) return NotFound(new { Message = "Room or image not found." });
            return NoContent();
        }

        [HttpPatch("{roomId}/images/{imageId}/primary")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetPrimaryImage(Guid roomId, Guid imageId)
        {
            var success = await _roomService.SetPrimaryRoomImageAsync(roomId, imageId);
            if (!success) return NotFound(new { Message = "Room or image not found." });
            return Ok(new { Message = "Primary image updated." });
        }
    }
}
