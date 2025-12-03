using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects
{
	public abstract record ImageForManipulationDto
	{
		[Required(ErrorMessage = "URL is a required field.")]
		public string? PhotoUrl { get; init; }
	}
}
