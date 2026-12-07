using AutoMapper;
using AutoMapper.Execution;
using MVCSession2.Entities;
using MVCSession2.Repositories.Class;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel.Members;
using MVCSession2.ViewModel.Trainer;

namespace MVCSession2.Servicies.Class
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }


        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync( int id, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetTrainerByIdAsync(id, ct);

            if (trainer == null)
                return null;

            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;
            var isPhoneNumberExists = await _trainerRepository.AnyAsync(m => m.PhoneNumber == model.Phone, ct);
            if (isPhoneNumberExists)
                return false;

            var isEmailExists = await _trainerRepository.AnyAsync(m => m.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id,ct: ct);

            return trainer is null? null: _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer =await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true ,ct: ct);
            if (trainer is null)
                return false;
            var isPhoneNumberExists = await _trainerRepository.AnyAsync(m => m.PhoneNumber == model.Phone && m.Id != id, ct);
            if (isPhoneNumberExists)
                return false;

            var isEmailExists = await _trainerRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<TrainerToUpdateViewModel, Trainer>(model,  trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;


        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id,tracking: true, ct);
            if (trainer is null)
                return false;


            var rowsAffected = await _trainerRepository.DeleteAsync(trainer, ct);
            return rowsAffected > 0;
        }
    }
}
