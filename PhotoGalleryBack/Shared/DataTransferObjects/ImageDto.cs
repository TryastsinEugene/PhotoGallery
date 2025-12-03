using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.DataTransferObjects
{
	public record ImageDto(Guid Id, string PhotoUrl, int Likes, int Dislikes);
}
