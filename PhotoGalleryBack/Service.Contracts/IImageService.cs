using Shared.DataTransferObjects;

namespace Service.Contracts
{
	public interface IImageService
	{
		Task<IEnumerable<ImageDto>> GetAllImagesFromAlbumAsync(Guid albumId, bool trackChanges);
		Task<ImageDto> GetImageFromAlbumAsync(Guid albumId, Guid id, bool trackChanges);
		Task<ImageDto> CreateImageForAlbumDtoAsync(Guid albumId, ImageForCreationDto imageDto, bool trackChanges);
		Task UpdateImageForAlbumAsync(Guid albumId, Guid id, ImageForUpdateDto imageDto, bool albumTrackChanges, bool imgTrackChanges);
		Task DeleteImageForAlbumAsync(Guid albumId, Guid id, bool trackChanges);
		Task LikeImageAsync(Guid albumId, Guid id, bool albumTrackChanges, bool imgTrackChanges);
		Task DislikeImageAsync(Guid albumId, Guid id, bool albumTrackChanges, bool imgTrackChanges);
	}
}
