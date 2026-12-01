using Microsoft.AspNetCore.Mvc;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using Microsoft.EntityFrameworkCore;
using MVCSession2.Repositories.Class;
using MVCSession2.Repositories.Interface;
using MVCSession2.ViewModel;
using MVCSession2.Servicies.Interfaces;



namespace MVCSession2.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }


        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           
            var plan = await _planService.GetAllAsync(ct);
            return View(plan);
            
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var result = await _planService.GetPlanToUpdatedViewModel(id,ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "can't be edited";
            }
            return View(result);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,  UpdatedPlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed To Update Plan");
                return View(UpdatedPlan);
            }
            else
            {
                TempData["SuccessMessage"] = "Plan updated successfuly";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToogleActivateState(int id, CancellationToken ct)
        {
            var result = await _planService.ToogleActivateState(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
                
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
                
            }
            return RedirectToAction(nameof(Index));





        }
    }
}
