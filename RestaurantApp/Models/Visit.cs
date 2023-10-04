using System;
namespace RestaurantApp.Models
{
	public class Visit
	{
		public int Id { get; set; }

		public string? UserId { get; set; }

		public virtual ApplicationUser? User { get; set; } = null;

		public DateTime VisitedAt { get; set; } = DateTime.Now;

        public Visit()
		{
		}
	}
}

