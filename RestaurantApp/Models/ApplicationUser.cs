using Microsoft.AspNetCore.Identity;

namespace RestaurantApp.Models 
{ 
    public class ApplicationUser: IdentityUser
    {
        public int? RestaurantId { get; set; }

		public virtual Restaurant? Restaurant { get; set; } = null;
    }
}
