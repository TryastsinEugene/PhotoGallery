
using Contracts;
using Entities.Models;
using Microsoft.IdentityModel.Tokens.Experimental;
using Service.Contracts;
using Shared.DataTransferObjects;

namespace Service
{
	public class ImageService : IImageService
	{
		private readonly IRepositoryManager _repositoryManager;
		public ImageService(IRepositoryManager repositoryManager)
		{
			_repositoryManager = repositoryManager;
		}

		public async Task<IEnumerable<ImageDto>> GetAllImagesFromAlbumAsync(Guid albumId, bool trackChanges)
		{
			await CheckIfAlbumExists(albumId, trackChanges);

			var images = await _repositoryManager.Image.GetAllImagesAsync(albumId, trackChanges);
			var imagesDto = images.Select(a => new ImageDto(
					a.Id,
					a.PhotoUrl,
					a.Likes,
					a.Dislikes
				));


			return imagesDto;
		}

		public async Task<ImageDto> GetImageFromAlbumAsync(Guid albumId, Guid id, bool trackChanges)
		{
			await CheckIfAlbumExists(albumId, trackChanges);

			var image = await GetImageAndCheckIfItExists(albumId, id, trackChanges);

			return new ImageDto(image.Id, image.PhotoUrl, image.Likes, image.Dislikes);
		}

		public async Task<ImageDto> CreateImageForAlbumDtoAsync(Guid albumId, ImageForCreationDto imageDto, bool trackChanges)
		{
			await CheckIfAlbumExists(albumId, trackChanges);

			var image = new Image();
			image.PhotoUrl = imageDto.PhotoUrl;

			_repositoryManager.Image.CreateImageForAlbum(albumId, image);
			await _repositoryManager.SaveAsync();

			var imageDb = new ImageDto(image.Id, image.PhotoUrl, image.Likes, image.Dislikes);
			return imageDb;
		}

		public async Task UpdateImageForAlbumAsync(Guid albumId, Guid id, ImageForUpdateDto imageDto, 
			bool albumTrackChanges, bool imgTrackChanges)
		{
			await CheckIfAlbumExists(albumId, albumTrackChanges);

			var imageDb = await GetImageAndCheckIfItExists(albumId, id, imgTrackChanges);

			imageDb.PhotoUrl = imageDto.PhotoUrl;
			await _repositoryManager.SaveAsync();
		}

		public async Task DeleteImageForAlbumAsync(Guid albumId, Guid id, bool trackChanges)
		{
			await CheckIfAlbumExists(albumId, trackChanges);

			var imageDb = await GetImageAndCheckIfItExists(albumId, id, trackChanges);

			_repositoryManager.Image.DeleteImage(imageDb);
			await _repositoryManager.SaveAsync();
		}

		public async Task LikeImageAsync(Guid albumId, Guid id, bool albumTrackChanges, bool imgTrackChanges)
		{
			await CheckIfAlbumExists(albumId, albumTrackChanges);

			var imageDb = await GetImageAndCheckIfItExists(albumId, id, imgTrackChanges);

			imageDb.Likes += 1;
			await _repositoryManager.SaveAsync();
		}

		public async Task DislikeImageAsync(Guid albumId, Guid id, bool albumTrackChanges, bool imgTrackChanges)
		{
			await CheckIfAlbumExists(albumId, albumTrackChanges);

			var imageDb = await GetImageAndCheckIfItExists(albumId, id, imgTrackChanges);

			imageDb.Dislikes += 1;
			await _repositoryManager.SaveAsync();
		}

		private async Task CheckIfAlbumExists(Guid id, bool trackChanges)
		{
			var album = await _repositoryManager.Album.GetAlbumAsync(id, trackChanges);
			if (album is null)
				throw new Exception("Album not found");
		}

		private async Task<Image> GetImageAndCheckIfItExists(Guid albumId, Guid id, bool trackChanges)
		{
			var image = await _repositoryManager.Image.GetImageAsync(albumId, id, trackChanges);
			if (image is null)
				throw new Exception("Image not found");

			return image;
		}

	}
}
