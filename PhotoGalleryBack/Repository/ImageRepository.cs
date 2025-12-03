using Contracts;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
	public class ImageRepository : RepositoryBase<Image>, IImageRepository
	{
		public ImageRepository(RepositoryContext repositoryContext) : base(repositoryContext)
		{
		}

		public async Task<IEnumerable<Image>> GetAllImagesAsync(Guid albumId, bool trackChanges)
		{
			return await FindByCondition(i => i.AlbumId.Equals(albumId), trackChanges).ToListAsync();
		}

		public async Task<Image> GetImageAsync(Guid albumId, Guid id, bool trackChanges) =>
			await FindByCondition(i => i.AlbumId.Equals(albumId) && i.Id.Equals(id), trackChanges).SingleOrDefaultAsync();
		

		public void CreateImageForAlbum(Guid albumId, Image image)
		{
			image.AlbumId = albumId;
			Create(image);
		}

		public void DeleteImage(Image image) => Delete(image);
	}
}
