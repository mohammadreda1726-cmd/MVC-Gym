using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC___Session_1.Context;

namespace MVC___Session_1.Controllers
{
    public class PlanController : Controller
    {
        // Database connection 
        private GymDbContext context = new GymDbContext ();
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
