using MVCSession2.Entities;
using MVCSession2.ViewModel.Trainer;

namespace MVCSession2.Servicies.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);
        public Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);


    }
}
