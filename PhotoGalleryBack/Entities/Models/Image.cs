using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	public class Image
	{
		[Column("ImageId")]
		public Guid Id { get; set; }

		[Required(ErrorMessage = "Photo URL is a required field.")]
		public string PhotoUrl { get; set; }
		public int Likes { get; set; }
		public int Dislikes { get; set; }

		[ForeignKey(nameof(Album))]
		public Guid AlbumId { get; set; }
		public Album Album { get; set; }
	}
}
