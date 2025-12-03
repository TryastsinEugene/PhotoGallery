
namespace Service.Contracts
{
	public interface IServiceManager
	{
		IAuthenticationService AuthenticationService { get; }
		IAlbumService AlbumService { get; }
		IImageService ImageService { get; }
	}
}
