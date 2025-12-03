
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects;

namespace PhotoGallery.Presentation.Controllers
{
	[Route("api/albums/{albumId}/images")]
	[ApiController]
	public class ImageController : ControllerBase
	{
		private readonly IServiceManager _serviceManager;

		public ImageController(IServiceManager serviceManager)
		{
			_serviceManager = serviceManager;
		}

		[HttpGet]
		public async Task<IActionResult> GetAllImages(Guid albumId)
		{
			var result = await _serviceManager.ImageService.GetAllImagesFromAlbumAsync(albumId, trackChanges: false);

			return Ok(result);
		}

		[HttpGet("{id:guid}", Name = "GetImageForAlbum")]
		public async Task<IActionResult> GetImageForAlbum(Guid albumId, Guid id)
		{
			var image = await _serviceManager.ImageService.GetImageFromAlbumAsync(albumId, id, trackChanges: false);

			return Ok(image);
		}

		[HttpPost]
		public async Task<IActionResult> CreateImageForAlbum(Guid albumId, [FromBody] ImageForCreationDto imageForCreationDto)
		{
			var createdImage = await _serviceManager.ImageService.CreateImageForAlbumDtoAsync(albumId, imageForCreationDto, trackChanges: false);

			return CreatedAtRoute("GetImageForAlbum", new { albumId, id = createdImage.Id }, createdImage);
		}

		[HttpPut("{id:guid}")]
		public async Task<IActionResult> UpdateImageForAlbum(Guid albumId, Guid id, [FromBody]ImageForUpdateDto imageForUpdateDto)
		{
			await _serviceManager.ImageService.UpdateImageForAlbumAsync(albumId, id, imageForUpdateDto, albumTrackChanges: false, imgTrackChanges: true);

			return NoContent();
		}

		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteImageForAlbum(Guid albumId, Guid id, [FromBody] ImageForUpdateDto imageForUpdateDto)
		{
			await _serviceManager.ImageService.DeleteImageForAlbumAsync(albumId, id, trackChanges: false);

			return NoContent();
		}

		[HttpPost("{id:guid}/like")]
		public async Task<IActionResult> LikeImage(Guid albumId, Guid id)
		{
			await _serviceManager.ImageService.LikeImageAsync(albumId, id, albumTrackChanges: false, imgTrackChanges: true);

			return NoContent();
		}

		[HttpPost("{id:guid}/dislike")]
		public async Task<IActionResult> DislikeImage(Guid albumId, Guid id)
		{
			await _serviceManager.ImageService.DislikeImageAsync(albumId, id, albumTrackChanges: false, imgTrackChanges: true);

			return NoContent();
		}
	}
}
