using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RestaurantApp.Controllers.Admin
{
    [Authorize(Roles = "Staff")]
	public class BaseController: Controller
	{
		public BaseController()
		{
		}
	}
}

