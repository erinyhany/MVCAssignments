using MVCSession2.ViewModel.MemberShip;

namespace MVCSession2.Servicies.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
    }
}
