using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Models
{
	public class Booking
	{
		public int Id { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		[DataType(DataType.DateTime)]
		public DateTime DateTime { get; set; }

		public string Phone { get; set; }

		public string Address { get; set; }

		public int NumberOfPeople { get; set; }

        public int RestaurantId { get; set; }

		public virtual Restaurant? Restaurant { get; set; } = null;


		public string? UserId { get; set; }

		public virtual IdentityUser? User { get; set; } = null;
    }
}
