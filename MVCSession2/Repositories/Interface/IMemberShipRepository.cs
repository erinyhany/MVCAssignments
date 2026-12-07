using System.Linq.Expressions;
using MVCSession2.Entities;
namespace MVCSession2.Repositories.Interface
{
    public interface IMemberShipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);

    }

}

