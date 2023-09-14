using System;
namespace RestaurantApp.Models
{
	public class Banquet
	{
		public int Id { get; set; }

		public string Name { get; set; }

        public int RestaurantId { get; set; }

        public virtual Restaurant? Restaurant { get; set; } = null;
    }
}

