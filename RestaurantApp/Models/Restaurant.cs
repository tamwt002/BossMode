using System;
namespace RestaurantApp.Models
{
	public class Restaurant
	{
		public int Id { get; set; }

		public string Name { get; set; }
		
		public int Capacity { get; set; }

		public int BookingFee { get; set; }

        public List<ApplicationUser> Staffs { get; } = new();
	}
}

