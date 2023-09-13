using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
	public class Booking
	{
		public int Id { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		[DataType(DataType.DateTime)]
		public DateTime DateTime { get; set; }

        [NotMapped]
        public string Date { get; set; }

        [NotMapped]
        public string Time { get; set; }

		public string Phone { get; set; }

		public string Address { get; set; }

		[Display(Name = "Number of People")]
		public int NumberOfPeople { get; set; }

		public string SpecialRequirements { get; set; }

		[NotMapped]
		public List<string> SpecialRequirementList { 
            get { return this.SpecialRequirements == null ? new List<string>() : this.SpecialRequirements.Split(",").ToList(); }
			set { this.SpecialRequirements = string.Join(",", value); }
         }

        public int RestaurantId { get; set; }

		public virtual Restaurant? Restaurant { get; set; } = null;


		public string? UserId { get; set; }

		public virtual ApplicationUser? User { get; set; } = null;
    }
}
