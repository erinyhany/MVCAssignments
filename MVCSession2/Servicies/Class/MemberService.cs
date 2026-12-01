using AutoMapper;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel;

namespace MVCSession2.Servicies.Class
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            //var memberViewModwl = Member.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    PhoneNumber = M.PhoneNumber,
            //    Gender = M.Gender.ToString()
            //});
            //return (memberViewModwl);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.GetMemberwithMembershipAsync(id, ct);

            if (member is null)
                return null;

            return _mapper.Map<Member,MemberDetailsViewModel>(member);
            //var memberDetails = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    PhoneNumber = member.PhoneNumber,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString("dd/MM/yyyy"),
            //    Address = $"{member.Address.Street}, {member.Address.BuildingNumber}, {member.Address.City}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToString()
            //};

            //return memberDetails;
        }


        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;
            var isPhoneNumberExists = await _memberRepository.AnyAsync(m => m.PhoneNumber == model.PhoneNumber, ct);
            if(isPhoneNumberExists)
                return false;

            var isEmailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            var member = _mapper.Map<Member>(model);
            var rowsAffected = await _memberRepository.AddAsync(member, ct);
            return rowsAffected > 0;
        }
    }
}
