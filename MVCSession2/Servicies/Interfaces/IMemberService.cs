using MVCSession2.ViewModel;

namespace MVCSession2.Servicies.Interfaces
{
    public interface IMemberService
    {
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

    }
}
