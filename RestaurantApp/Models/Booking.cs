using System;
using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Models
{
	public class Booking
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		[DataType(DataType.DateTime)]
		public string Phone { get; set; }
		public int NumberOfPeople { get; set; }
	}
}

