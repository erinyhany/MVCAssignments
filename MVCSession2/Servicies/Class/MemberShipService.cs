using AutoMapper;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel.MemberShip;

namespace MVCSession2.Servicies.Class
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memberShips = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(null, ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }
    }
}
