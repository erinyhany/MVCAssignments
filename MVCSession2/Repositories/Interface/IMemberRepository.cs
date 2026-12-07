using MVCSession2.Entities;
using System.Linq.Expressions;

namespace MVCSession2.Repositories.Interface
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberwithMembershipAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool Tracking=false, CancellationToken ct = default);
        //? If there is not member with the given id, it will return null.
        //Tarcking : If true, the entity will be tracked by the context, otherwise it will not be tracked.
        //Tracking means that the entity will be monitored for changes, and any modifications made to it will be persisted to the database when SaveChanges is called.
        //If Tracking is false, the entity will not be monitored for changes, and any modifications made to it will not be persisted to the database.
        //Tracking = أنا ناوية أعدل البيانات وأحفظ التعديلات.
        //No Tracking = أنا عايزة أقرأ البيانات وأعرضها بس

        Task<int> UpdateAsync(CancellationToken ct=default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
