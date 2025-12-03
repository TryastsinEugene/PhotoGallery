using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects;

namespace PhotoGallery.Presentation.Controllers
{
	[Route("api/albums")]
	[ApiController]
	public class AlbumController : ControllerBase
	{
		private readonly IServiceManager _service;

		public AlbumController(IServiceManager service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAlbums()
		{
			var result = await _service.AlbumService.GetAllAlbumsAsync(trackChanges: false);

			return Ok(result);
		}

		[HttpGet("userId/{userId}")]
		public async Task<IActionResult> GetAlbumsByUserId(string userId)
		{
			var albums = await _service.AlbumService.GetAllAlbumsByUserIdAsync(userId, trackChanges: false);

			return Ok(albums);
		}

		[HttpGet("{id:guid}", Name = "GetAlbum")]
		public async Task<IActionResult> GetAlbum(Guid id)
		{
			var album = await _service.AlbumService.GetAlbumAsync(id, trackChanges: false);

			return Ok(album);
		}

		[HttpPost("{userId}")]
		public async Task<IActionResult> CreateAlbum(string userId, [FromBody] AlbumForCreationDto albumForCreationDto)
		{
			var createdAlbum = await _service.AlbumService.CreateAlbumAsync(userId, albumForCreationDto);

			return CreatedAtRoute("GetAlbum", new { id = createdAlbum.Id }, createdAlbum);
		}

		[HttpPut("{userId}/{id:guid}")]
		public async Task<IActionResult> UpdateAlbum(string userId, Guid id, [FromBody] AlbumForUpdateDto albumForUpdateDto)
		{
			await _service.AlbumService.UpdateAlbumAsync(userId, id, albumForUpdateDto, trackChanges: true);

			return NoContent();
		}

		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteAlbum(Guid id)
		{
			await _service.AlbumService.DeleteAlbumAsync(id, trackChanges: false);

			return NoContent();
		}

	}
}
