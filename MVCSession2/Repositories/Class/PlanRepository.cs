using Microsoft.EntityFrameworkCore;
using MVCSession2.Entities;
using MVCSession2.Contexts;
using MVCSession2.Repositories.Interface;

namespace MVCSession2.Repositories.Class
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync();
            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {

                return await _dbContext.SaveChangesAsync(ct);

            }
            catch(Exception ex)
            {
               Console.WriteLine(ex.Message);
                return 0;
            }   
        }
    }
}
