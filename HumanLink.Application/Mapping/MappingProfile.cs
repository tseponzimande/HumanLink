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

            #region Profile

            CreateMap<User, ProfileDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            CreateMap<UpdateProfileDto, User>();

            #endregion

            #region Admin

            CreateMap<User, AdminUserDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore())
                .ForMember(dest => dest.IsLockedOut,
                    opt => opt.MapFrom(src => src.LockoutEnd != null && src.LockoutEnd > DateTimeOffset.UtcNow));

            #endregion

            #region Cases

            CreateMap<SaveCaseDto, MissingPersonCase>()
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.AgeWhenMissing, opt => opt.Ignore())
                .ForMember(dest => dest.LastSeenAt, opt => opt.Ignore());

            CreateMap<CasePhoto, CasePhotoDto>();

            CreateMap<MissingPersonCase, CaseDetailsDto>()
                .ForMember(dest => dest.Photos, opt => opt.MapFrom(src =>
                    src.Photos.OrderByDescending(p => p.IsMain).ThenBy(p => p.CreatedAt)))
                .ForMember(dest => dest.CanEdit, opt => opt.Ignore())
                .ForMember(dest => dest.CanDelete, opt => opt.Ignore());

            CreateMap<MissingPersonCase, MyCaseListItemDto>()
                .ForMember(dest => dest.MainPhotoUrl, opt => opt.MapFrom(src =>
                    src.Photos.Where(p => p.IsMain).Select(p => p.PhotoUrl).FirstOrDefault()
                    ?? src.Photos.Select(p => p.PhotoUrl).FirstOrDefault()));

            #endregion

            #region Public cases

            CreateMap<MissingPersonCase, PublicCaseListItemDto>()
                .ForMember(dest => dest.MainPhotoUrl, opt => opt.MapFrom(src =>
                    src.Photos.Where(p => p.IsMain).Select(p => p.PhotoUrl).FirstOrDefault()
                    ?? src.Photos.Select(p => p.PhotoUrl).FirstOrDefault()))
                .ForMember(dest => dest.DaysMissing, opt => opt.MapFrom(src =>
                    (int)Math.Max(0, Math.Floor((DateTime.UtcNow - src.LastSeenAt).TotalDays))));

            CreateMap<MissingPersonCase, PublicCaseDetailsDto>()
                .ForMember(dest => dest.Photos, opt => opt.MapFrom(src =>
                    src.Photos.OrderByDescending(p => p.IsMain).ThenBy(p => p.CreatedAt)))
                .ForMember(dest => dest.ContactIsPublic, opt => opt.Ignore())
                .ForMember(dest => dest.ContactName, opt => opt.Ignore())
                .ForMember(dest => dest.ContactPhone, opt => opt.Ignore())
                .ForMember(dest => dest.ContactEmail, opt => opt.Ignore())
                .ForMember(dest => dest.DaysMissing, opt => opt.Ignore());

            #endregion

            #region Moderation

            CreateMap<MissingPersonCase, ModerationCaseListItemDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner.FirstName + " " + src.Owner.LastName))
                .ForMember(dest => dest.PhotoCount, opt => opt.MapFrom(src => src.Photos.Count))
                .ForMember(dest => dest.MainPhotoUrl, opt => opt.MapFrom(src =>
                    src.Photos.Where(p => p.IsMain).Select(p => p.PhotoUrl).FirstOrDefault()
                    ?? src.Photos.Select(p => p.PhotoUrl).FirstOrDefault()));

            CreateMap<User, CaseOwnerDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

            #endregion
        }
    }
}