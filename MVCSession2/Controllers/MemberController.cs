using Microsoft.AspNetCore.Mvc;
using MVCSession2.Servicies.Class;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel;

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
                TempData["ErrorMessage"]= "Member not found ";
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

    }
}

