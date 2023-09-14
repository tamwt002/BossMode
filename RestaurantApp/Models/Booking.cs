using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
	public class Booking
	{
		public int Id { get; set; }

		[Display(Name = "First Name")]
		public string FirstName { get; set; }

		[Display(Name = "Last Name")]
		public string LastName { get; set; }

		[DataType(DataType.DateTime)]
		[DisplayFormat(DataFormatString = "{0:dd/MM/yy hh:mm tt}")]
		public DateTime DateTime { get; set; }

		[NotMapped]
		public string Date { get; set; }

		[NotMapped]
		public string Time { get; set; }

		public string Phone { get; set; }

		public string? Address { get; set; }

		[Display(Name = "Number of People")]
		public int NumberOfPeople { get; set; }

		[Display(Name = "Special Requirements")]
		public string? SpecialRequirements { get; set; }

		[NotMapped]
		public List<string>? SpecialRequirementList
		{
			get { return SpecialRequirements == null ? new List<string>() : SpecialRequirements.Split(",").ToList(); }
			set { SpecialRequirements = string.Join(",", value); }
		}

		public string? Banquet { get; set; }

		public int RestaurantId { get; set; }

		public virtual Restaurant? Restaurant { get; set; } = null;

		public string? UserId { get; set; }

		public virtual ApplicationUser? User { get; set; } = null;
	}
}
