using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using System.Linq.Expressions;
namespace MVCSession2.Repositories.Class
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }


        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate=null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
                                         .Include(ms => ms.Member)
                                         .Include(ms => ms.Plan);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(ms => ms.StartDate).ToListAsync();
        }
    }
}
