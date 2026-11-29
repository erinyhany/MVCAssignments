using MVCSession2.Models;
using MVCSession2.Contexts;
using MVCSession2.Entities;


namespace MVCSession2.Repositories.Interface
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);   

    }
}
