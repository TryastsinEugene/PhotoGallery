using Contracts;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Service.Contracts;

namespace Service
{
	public sealed class ServiceManager : IServiceManager
	{
		private readonly Lazy<IAuthenticationService> _authenticationService;
		private readonly Lazy<IAlbumService> _albumService;
		private readonly Lazy<IImageService> _imageService;

		public ServiceManager(IRepositoryManager repositoryManager, UserManager<User> userManager, 
			IConfiguration configuration)
		{
			_authenticationService = new Lazy<IAuthenticationService>(() =>
			new AuthenticationService(userManager, configuration));

			_albumService = new Lazy<IAlbumService>(() =>
			new AlbumService(repositoryManager, userManager));

			_imageService = new Lazy<IImageService>(() =>
			new ImageService(repositoryManager));
		}

		public IImageService ImageService => _imageService.Value;
		public IAlbumService AlbumService => _albumService.Value;
		public IAuthenticationService AuthenticationService => _authenticationService.Value;
	}
}
