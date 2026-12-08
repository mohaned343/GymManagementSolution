using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Ropositories.Classes;
using GymManagement.Ropositories.Interfaces;
using GymManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRopository _planRopository;

        public IMemberShipRopository _MemberShipRopository { get; }

        //private readonly IPlanRopository _planRopository = new PlanRopository();

        public PlanController(IPlanRopository planRopository , IMemberShipRopository memberShipRopository) 
        {
            _planRopository = planRopository;
            _MemberShipRopository = memberShipRopository;
        }
        public IActionResult IndexTast()
        {
            return View();
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRopository.GetPlansAsync(ct);
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Name = p.Name,
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive,
            });
            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRopository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberShipAsync = await _MemberShipRopository.AnyAsync(p => p.PlanId == id && p.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
           

            return View(planViewModel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel UpdatePlan, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(UpdatePlan);
            var plan = await _planRopository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberShipAsync = await _MemberShipRopository.AnyAsync(p => p.PlanId == id && p.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatePlan.Description;
            plan.DurationDays = UpdatePlan.DurationDays;
            plan.Price = UpdatePlan.Price;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRopository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan update successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(UpdatePlan);
            }


        }



    }
}
