
using Entities.Models;

namespace Contracts
{
	public interface IAlbumRepository
	{
		Task<IEnumerable<Album>> GetAlbumsAsync(bool trackChanges);
		Task<Album> GetAlbumAsync(Guid albumId, bool trackChanges);
		void CreateAlbum(string userId, Album album);
		void Delete(Album album);
	}
}
