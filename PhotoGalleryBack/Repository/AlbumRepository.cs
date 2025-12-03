
using Contracts;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
	public class AlbumRepository : RepositoryBase<Album>, IAlbumRepository
	{
		public AlbumRepository(RepositoryContext repositoryContext) : base(repositoryContext)
		{
		}

		public async Task<IEnumerable<Album>> GetAlbumsAsync(bool trackChanges) =>
			await FindAll(trackChanges)
			.Include(a => a.Images)
			.OrderBy(a => a.Name)
			.ToListAsync();

		public async Task<Album> GetAlbumAsync(Guid albumId, bool trackChanges) =>
			await FindByCondition(a => a.Id.Equals(albumId), trackChanges)
			.Include(a => a.Images)
			.SingleOrDefaultAsync();

		public void CreateAlbum(string userId, Album album)
		{
			album.UserId = userId;
			Create(album);
		}

		public void DeleteAlbum(Album album) => Delete(album);
	}
}
