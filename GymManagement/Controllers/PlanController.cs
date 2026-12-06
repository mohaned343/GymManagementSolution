using GymManagement.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext DbContext = new GymDbContext();
        public IActionResult IndexTast()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await DbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
