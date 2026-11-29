using Microsoft.AspNetCore.Mvc;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using Microsoft.EntityFrameworkCore;
using MVCSession2.Repositories.Class;
using MVCSession2.Repositories.Interface;
using MVCSession2.ViewModel;



namespace MVCSession2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }


        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var PlansViewModel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            {
                return View(PlansViewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            var ViewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(ViewModel);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,  UpdatedPlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatedPlan.Description;
            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if(result > 0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Failed to update plan.");
                return View(UpdatedPlan);
            }
            
        }
    }
}
