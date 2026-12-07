using AutoMapper;
using MVCSession2.Entities;
using MVCSession2.Entities.Enums;
using MVCSession2.ViewModel.Members;
using MVCSession2.ViewModel.MemberShip;
using MVCSession2.ViewModel.Trainer;

namespace MVCSession2.Profilies
{
    //AutoMapper make Mapping automatically between properties with the same name and type in the source and destination objects.
    //But if the properties have different names or types, you need to configure the mapping explicitly using CreateMap and ForMember methods.
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMapping();
            
        }

        private void CreateMapping()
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



            //in UpdatedMemberViewModel you have building number, street, and city properties, but in Member entity you have an Address property of type Address complex (different in Source).
            //So you need to map the Address property of Member to the corresponding properties of UpdatedMemberViewModel.
            CreateMap<Member, UpdatedMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));


            //Memder.Address.city [destination has complex properties] --> so i can't use ReverseMap() and ForMember()
            CreateMap<UpdatedMemberViewModel, Member>()
                        .ForMember(dest => dest.Address, opt => opt.Ignore()) // Ignore the Address property in Member
                        .AfterMap((src, dest) =>
                        {
                            dest.Address = new Address
                            {
                                BuildingNumber = src.BuildingNumber,
                                Street = src.Street,
                                City = src.City
                            };

                            dest.UpdatedAt = DateTime.Now; 
                        });
            //ANOTHER WAY TO MAP UpdatedMemberViewModel TO Member
            //CreateMap<UpdatedMemberViewModel, Member>()
            //    .ForMember(dest => dest.Address, opt => opt..Ignore()) 
            //    .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City))


            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $" {src.Address.BuildingNumber}, {src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.PhoneNumber,opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Speciality,opt => opt.MapFrom(src => src.Speciality))
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                    City = src.City
                }));

            CreateMap < MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        }
    }
}
