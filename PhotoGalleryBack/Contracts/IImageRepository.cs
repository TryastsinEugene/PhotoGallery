
using Entities.Models;

namespace Contracts
{
	public interface IImageRepository
	{
		Task<IEnumerable<Image>> GetAllImagesAsync(Guid albumId, bool trackChanges);
		Task<Image> GetImageAsync(Guid albumId, Guid id, bool trackChanges);
		void CreateImageForAlbum(Guid albumId, Image image);
		void DeleteImage(Image image);
	}
}
