using MVCSession2.ViewModel.Members;

namespace MVCSession2.Servicies.Interfaces
{
    public interface IMemberService
    {
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<UpdatedMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct);
        Task<bool> UpdateMemberDetailAsync(int id, UpdatedMemberViewModel model, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);

    }
}
