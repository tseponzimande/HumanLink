namespace HumanLink.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Auth

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            CreateMap<User, UserDto>()
                .ForMember(dest => dest, opt => opt.Ignore());

            #endregion

            #region Profile

            CreateMap<User, ProfileDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            CreateMap<UpdateProfileDto, User>();

            #endregion

            #region Admin

            CreateMap<User, AdminUserDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore())
                .ForMember(dest => dest.IsLockedOut, opt => opt.MapFrom(src => src.LockoutEnd != null && src.LockoutEnd > DateTimeOffset.UtcNow));

            #endregion
        }
    }
}