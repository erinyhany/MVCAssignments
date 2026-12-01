using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using System.Linq.Expressions;


namespace MVCSession2.Repositories.Class
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetMemberwithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberSubscriptions
                                                                        .Where(Mb => Mb.EndDate > DateTime.Now)
                                                                        .OrderBy(Mb => Mb.StartDate)
                                                                        .Take(1))
                                                          .ThenInclude(Mb => Mb.Plan).FirstOrDefaultAsync(m => m.Id == id, ct);

        }
    }
}
