using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models 
{ 
    public class ApplicationUser: IdentityUser
    {
		[Display(Name = "First Name")]
        public string? FirstName { get; set; }

		[Display(Name = "Last Name")]
        public string? LastName { get; set; }

        public int? RestaurantId { get; set; }

        public int? Point { get; set; } = 0;

        public string Membership { get; set; } = "normal";

		public virtual Restaurant? Restaurant { get; set; } = null;

        public List<Visit> Visits { get; set; }
    }
}
