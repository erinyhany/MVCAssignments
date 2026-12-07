using AutoMapper;
using MVCSession2.Entities;
using MVCSession2.Repositories.Interface;
using MVCSession2.Servicies.Interfaces;
using MVCSession2.ViewModel.Members;

namespace MVCSession2.Servicies.Class
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;
        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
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

        public async Task<UpdatedMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, ct: ct); //C# considers ct the second parameter, which is bool Tracking.But ct is a CancellationToken, not a bool  && // First ct = Parameter name in the called method.
                                                                                                                                                                                                            // Second ct = Variable name in your current method.
            return member is null ? null : _mapper.Map<UpdatedMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberDetailAsync(int id, UpdatedMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id,Tracking:true, ct);
            if(member is null)
                return false;

            var isPhoneNumberExists = await _memberRepository.AnyAsync(m => m.PhoneNumber == model.PhoneNumber&& m.Id != id, ct);
            if (isPhoneNumberExists)
                return false;

            var isEmailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email&& m.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<UpdatedMemberViewModel, Member>(model, member);  //Map the UpdatedMemberViewModel data to the existing member entity [Tracked entity]
            return await _memberRepository.UpdateAsync( ct) > 0;
            



            //_mapper.Map<Member>(model);  --> Create a new member object and map the UpdatedMemberViewModel data inside it
            //if i used this line, it will appear data missing because the mapper will create a new member object and map the UpdatedMemberViewModel data inside it,
            //but it will not have the Id of the member we want to update, so it will create a new member instead of updating the existing one.

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, Tracking: true, ct);
            if (member is null)
                return false;

            //Check if the member has any active memberships or not. If the member has any active memberships, we cannot delete the member.
            var hasActiveMemberships = await _memberShipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct);
            if (hasActiveMemberships)
                return false;

            var rowsAffected = await _memberRepository.DeleteAsync(member, ct);
            return rowsAffected > 0;
        }
    }
}
