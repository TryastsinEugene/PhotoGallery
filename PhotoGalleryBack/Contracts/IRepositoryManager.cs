
namespace Contracts
{
	public interface IRepositoryManager
	{
		IAlbumRepository Album { get; }
		IImageRepository Image { get; }
		Task SaveAsync();
	}
}
