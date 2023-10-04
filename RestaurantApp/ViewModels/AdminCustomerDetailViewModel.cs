using System;
using RestaurantApp.Models;

namespace RestaurantApp.ViewModels
{
	public class AdminCustomerDetailViewModel
	{
		public ApplicationUser Customer { get; set; }
		public List<Visit> VisitsThisMonth { get; set; }
		public List<Visit> VisitsLastMonth { get; set; }
	}
}

