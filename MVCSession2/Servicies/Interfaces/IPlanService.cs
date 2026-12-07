using MVCSession2.ViewModel.Members;
using MVCSession2.ViewModel.Plans;

namespace MVCSession2.Servicies.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<UpdatedPlanViewModel> GetPlanToUpdatedViewModel(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct);
        Task<bool> ToogleActivateState(int id, CancellationToken ct);


    }
}
