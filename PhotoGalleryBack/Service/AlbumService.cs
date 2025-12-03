
using Contracts;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Service.Contracts;
using Shared.DataTransferObjects;

namespace Service
{
	public class AlbumService : IAlbumService
	{
		private readonly IRepositoryManager _repository;
		private readonly UserManager<User> _userManager;

		public AlbumService(IRepositoryManager repositoryManager, UserManager<User> userManager)
		{
			_repository = repositoryManager;
			_userManager = userManager;
		}
		public async Task<IEnumerable<AlbumDto>> GetAllAlbumsAsync(bool trackChanges)
		{
			var albums = await _repository.Album.GetAlbumsAsync(trackChanges);
			
			var albumsDto = albums.Select(a => new AlbumDto
			(
				a.Id,
				a.Name,
				a.Images?.FirstOrDefault()?.PhotoUrl
			)).ToList();

			return albumsDto;
		}

		public async Task<AlbumDto> GetAlbumAsync(Guid albumId, bool trackChanges)
		{
			var album = await _repository.Album.GetAlbumAsync(albumId, trackChanges);
			if(album is null)
				throw new Exception("Album not found");

			var albumDto = new AlbumDto(album.Id, album.Name, album.Images?.FirstOrDefault()?.PhotoUrl);

			return albumDto;
		}

		public async Task<AlbumDto> CreateAlbumAsync(string userId, AlbumForCreationDto albumDto)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user is null)
				throw new Exception("User not found");

			var album = new Album
			{
				Name = albumDto.Name
			};

			_repository.Album.CreateAlbum(userId, album);
			await _repository.SaveAsync();

			var albumToReturn = new AlbumDto
			(
				album.Id,
				album.Name,
				album.Images?.FirstOrDefault()?.PhotoUrl
			);

			return albumToReturn;
		}

		public async Task UpdateAlbumAsync(string userId, Guid albumId, AlbumForUpdateDto album, bool trackChanges)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user is null)
				throw new Exception("User not found");

			var albumDb = await _repository.Album.GetAlbumAsync(albumId, trackChanges);
			if (albumDb is null)
				throw new Exception("Album not found");

			albumDb.Name = album.Name;
			await _repository.SaveAsync();
		}

		public async Task DeleteAlbumAsync(Guid albumId, bool trackChanges)
		{
			var albumDb = await _repository.Album.GetAlbumAsync(albumId, trackChanges);
			if (albumDb is null)
				throw new Exception("Album not found");

			_repository.Album.Delete(albumDb);
			await _repository.SaveAsync();
		}

		public async Task<IEnumerable<AlbumDto>> GetAllAlbumsByUserIdAsync(string userId, bool trackChanges)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user is null)
				throw new Exception("User not found");

			var albums = await _repository.Album.GetAlbumsAsync(trackChanges);

			var albumsDto = albums.Where(a => a.UserId.Equals(userId)).Select(a => new AlbumDto
			(
				a.Id,
				a.Name,
				a.Images?.FirstOrDefault()?.PhotoUrl
			)).ToList();

			return albumsDto;
		}
	}
}
