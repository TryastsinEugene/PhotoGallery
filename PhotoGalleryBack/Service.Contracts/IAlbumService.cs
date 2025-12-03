using Shared.DataTransferObjects;

namespace Service.Contracts
{
	public interface IAlbumService
	{
		Task<IEnumerable<AlbumDto>> GetAllAlbumsAsync(bool trackChanges);
		Task<IEnumerable<AlbumDto>> GetAllAlbumsByUserIdAsync(string userId, bool trackChanges);
		Task<AlbumDto> GetAlbumAsync(Guid albumId, bool trackChanges);
		Task<AlbumDto> CreateAlbumAsync(string userId, AlbumForCreationDto album);
		Task UpdateAlbumAsync(string userId, Guid albumId, AlbumForUpdateDto album, bool trackChanges);
		Task DeleteAlbumAsync(Guid albumId, bool trackChanges);
	}
}
