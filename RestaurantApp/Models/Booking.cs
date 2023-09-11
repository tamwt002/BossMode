using System;
using System.ComponentModel.DataAnnotations;
using System.Net;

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
    }
}
