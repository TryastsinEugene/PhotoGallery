
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	public class Album
	{
		[Column("AlbumId")]
		public Guid Id { get; set; }

		[Required(ErrorMessage = "Album name is a required field.")]
		[MaxLength(60, ErrorMessage = "Maximum length for the Name is 30 characters")]
		public string Name { get; set; }

		public ICollection<Image>? Images { get; set; } = new List<Image>();

		[ForeignKey(nameof(User))]
		public string UserId { get; set; }
		public User? User { get; set; }
	}
}
