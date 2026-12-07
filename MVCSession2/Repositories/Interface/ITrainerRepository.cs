using MVCSession2.Entities;
using System.Linq.Expressions;

namespace MVCSession2.Repositories.Interface
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {


        Task<Trainer?> GetTrainerByIdAsync (int id, CancellationToken ct = default);

    }
}
