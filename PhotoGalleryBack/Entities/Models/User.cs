
using Microsoft.AspNetCore.Identity;

namespace Entities.Models
{
	public class User : IdentityUser
	{
		public string FirstName { get; set; }

		public ICollection<Album>? Albums { get; set; } = new List<Album>();
	}
}
