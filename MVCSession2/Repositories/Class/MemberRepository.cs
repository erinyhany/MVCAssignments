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
            _dbContext = dbContext;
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


        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await (Tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct):_dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {

                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }

        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            
            try
            {
                _dbContext.Members.Remove(member);
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }

        }
    }
}
