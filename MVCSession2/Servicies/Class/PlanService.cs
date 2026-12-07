using MVCSession2.Entities;
using MVCSession2.Repositories.Class;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.Models;
using System.Runtime.InteropServices;
using MVCSession2.ViewModel.Plans;

namespace MVCSession2.Servicies.Class
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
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
            return PlansViewModel;

        }

        public async Task<UpdatedPlanViewModel> GetPlanToUpdatedViewModel(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
                return null;
            
            var hascurrentMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMembership)
                return null;

            var ViewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return ViewModel;
        }


        public async Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct)
        {


            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
                return false;

            var hascurrentMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMembership)
                return false;


            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
                return result > 0;
            
            
        }



        public async Task<bool> ToogleActivateState(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null)
                return false;
            var hascurrentMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMembership && plan.IsActive)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct)>0;
        }

        
    }
}
