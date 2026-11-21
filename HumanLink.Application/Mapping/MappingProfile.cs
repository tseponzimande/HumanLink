using HumanLink.Application.DTOs.Auth.Requests;
using HumanLink.Application.DTOs.Auth.Response;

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
                .ForMember(dest => dest.role, opt => opt.Ignore());

            #endregion
        }
    }
}
