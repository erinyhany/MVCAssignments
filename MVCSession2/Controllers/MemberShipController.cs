using Microsoft.AspNetCore.Mvc;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;

namespace MVCSession2.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;
        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public async Task<IActionResult> Index()
        {
            var memberShips = await _memberShipService.GetAllMemberShipsAsync();
            return View(memberShips);
        }
    }
}
