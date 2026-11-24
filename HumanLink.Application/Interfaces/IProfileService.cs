namespace HumanLink.Application.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileDto> GetMyProfileAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<ProfileDto> UpdateMyProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken = default);
        Task<ProfileDto> UploadProfilePictureAsync(Guid userId, Stream imageStream, CancellationToken cancellationToken = default);
        Task<ProfileDto> DeleteProfilePictureAsync(Guid userId, CancellationToken cancellationToken = default);
        Task DeactivateAccountAsync(Guid userId, DeactivateAccountDto dto, CancellationToken cancellationToken = default);
    }
}
