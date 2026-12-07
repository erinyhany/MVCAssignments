using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using System.Linq.Expressions;

namespace MVCSession2.Repositories.Class
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;
        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync();
        }

        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct)
        {
            var trainer =await _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
            return trainer;
        }
        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
            
        }

        public Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {

            _dbContext.Trainers.Add(trainer);
            return _dbContext.SaveChangesAsync(ct);
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate,bool tracking=false, CancellationToken ct = default)
        {
            return await (!tracking ? _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct) : _dbContext.Trainers.FirstOrDefaultAsync(predicate, ct));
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

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            try
            {
                _dbContext.Trainers.Remove(trainer);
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
