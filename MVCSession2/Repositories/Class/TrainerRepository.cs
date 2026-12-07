using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using System.Linq.Expressions;

namespace MVCSession2.Repositories.Class
{
    public class TrainerRepository :GenericRepository<Trainer>,  ITrainerRepository
    {
        private readonly GymDbContext _dbContext;
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct)
        {
            var trainer =await _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
            return trainer;
        }

    }
}
