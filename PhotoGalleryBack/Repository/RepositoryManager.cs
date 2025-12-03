
using Contracts;

namespace Repository
{
	public sealed class RepositoryManager : IRepositoryManager
	{
		private readonly RepositoryContext _repositoryContext;
		private readonly Lazy<IAlbumRepository> _albumRepository;
		private readonly Lazy<IImageRepository> _imageRepository;

		public RepositoryManager(RepositoryContext repositoryContext)
		{
			_repositoryContext = repositoryContext;
			_albumRepository = new Lazy<IAlbumRepository>(() => 
			new AlbumRepository(repositoryContext));
			_imageRepository = new Lazy<IImageRepository>(() => 
			new ImageRepository(repositoryContext));
		}

		public IImageRepository Image => _imageRepository.Value;
		public IAlbumRepository Album => _albumRepository.Value;
		public async Task SaveAsync() => await _repositoryContext.SaveChangesAsync();
	}
}
