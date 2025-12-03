using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects
{
	public abstract record AlbumForManipulationDto
	{
		[Required(ErrorMessage = "Album name is a required field.")]
		[MaxLength(60, ErrorMessage = "Maximum length for the Name is 30 characters")]
		public string? Name { get; init; }
	}
}
