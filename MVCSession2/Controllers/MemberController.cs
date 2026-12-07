using Microsoft.AspNetCore.Mvc;
using MVCSession2.Servicies.Class;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel.Members;

namespace MVCSession2.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);

        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found ";
                return RedirectToAction(nameof(Index));
            }
            return View(result);

        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to create member.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        { 
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatedMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _memberService.UpdateMemberDetailAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to update member.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        { 
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member. The member may have active memberships.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }


    }
}

