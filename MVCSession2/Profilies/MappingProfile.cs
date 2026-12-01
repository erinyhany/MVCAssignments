using AutoMapper;
using MVCSession2.Entities;
using MVCSession2.Entities.Enums;
using MVCSession2.ViewModel;

namespace MVCSession2.Profilies
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMemberMapping();
            
        }

        private void CreateMemberMapping()
        {
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender,
                 opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.Street}, {src.Address.BuildingNumber}, {src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Status))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().EndDate.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                    City = src.City
                }));


        }
    }
}
