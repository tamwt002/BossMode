using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
	public class Restaurant
	{
		public int Id { get; set; }

		public string Name { get; set; }

		public int Capacity { get; set; }


		public int BookingFee { get; set; }

		[Display(Name = "Opening Days")]
		public string OpeningDays { get; set; }

		[NotMapped]
		[Display(Name = "Opening Days")]
		public List<string> OpeningDayList
		{
			get { return OpeningDays == null ? new List<string>() : OpeningDays.Split(",").ToList(); }
			set { OpeningDays = string.Join(",", value); }
		}

		[Display(Name = "Opening Hours")]
		public string OpeningHours { get; set; }

		[NotMapped]
		[Display(Name = "Opening Hours")]
		public List<string> OpeningHourList
		{
			get { return OpeningHours == null ? new List<string>() : OpeningHours.Split(",").ToList(); }
			set { OpeningHours = string.Join(",", value); }
		}

		public List<ApplicationUser> Staffs { get; } = new();
	}
}

